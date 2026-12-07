#!/usr/bin/env python3
"""Exports the content snapshot to spreadsheets: docs/data/athanor-data.xlsx (one tab per table) and one CSV per tab.

Reads tools/content/snapshot.json (Athanor > Content > Write Snapshot) and lang/vi.json. Standard library only.
Run: python3 tools/content/export_sheets.py
"""
import csv
import json
import zipfile
from pathlib import Path
from xml.sax.saxutils import escape

ROOT = Path(__file__).resolve().parents[2]
SNAPSHOT = ROOT / "tools/content/snapshot.json"
LANG_VI = ROOT / "Athanor/Assets/Resources/lang/vi.json"
OUT = ROOT / "docs/data"
LONG_MAX = 2**63 - 1
# Rarities.RarityOf: tier 0 starter, 1-11 by pairs, 12 WorldSeed
RARITY = ["Starter", "Common", "Uncommon", "Uncommon", "Rare", "Rare", "Epic", "Epic", "Legendary", "Legendary",
          "Mythic", "Mythic", "WorldSeed"]
RARITY[1] = "Common"
RANK = {r: i for i, r in enumerate(["Starter", "Common", "Uncommon", "Rare", "Epic", "Legendary", "Mythic", "WorldSeed"])}
STARS = {"Common": 1, "Uncommon": 2, "Rare": 3, "Epic": 4, "Legendary": 5, "Mythic": 6}
# Ignite.cs Score: what each catalyst effect does to a reaction (group, rule)
CATALYST_EFFECTS = {
    "KindDouble": ("multiply", "x2 when a {kind} is in the reaction"),
    "CentreTwice": ("multiply", "x2 when the reaction touches the centre tile"),
    "FirstTriple": ("multiply", "x3 on the first reaction of each trial"),
    "DiscoveryTriple": ("multiply", "x{three} on a new discovery"),
    "ComboBonus": ("multiply", "x{amount} for 3 or more materials"),
    "PairBonus": ("multiply", "x{amount} for 2 materials"),
    "TierDouble": ("multiply", "x2 when the result is tier {amount} or higher"),
    "StarterDouble": ("multiply", "x2 with {amount} or more starting materials"),
    "ChainFrom": ("multiply", "x2 from chain step {amount} on"),
    "DepthScale": ("multiply", "x(1 + {amount} x (depth - 1))"),
    "AllScale": ("multiply", "x{amount} on every reaction"),
    "ChainPlus": ("chain", "chain step counts {n} higher"),
    "FlatPerReaction": ("add", "+{amount} per reaction"),
    "EmptyTileBonus": ("add", "+{amount} per empty tile"),
    "Diagonals": ("bench", "diagonal neighbours react"),
    "HeatPlus": ("bench", "+{amount} Reaction Index for heat round a hub"),
    "Salvage": ("bench", "discoveries left on the bench go back to the rack"),
    "FreeDiscovery": ("resource", "first new discovery of each depth costs no trial"),
    "ExtraTrial": ("resource", "+{n} trial(s) each depth"),
    "ExtraHand": ("resource", "+{n} card(s) each trial"),
    "ExtraRedraw": ("resource", "+{n} redraw(s) each depth"),
    "SecondChance": ("resource", "once a run, a lost depth gets {amount} more trials"),
}
FORMULA = [
    ("base", "potencyByTier[result tier] x (materials in the reaction - 1)", "Ignite.cs Score"),
    ("attuned aspect", "the hub's Attuned aspect adds tiers to the base when a material of its kind is in the reaction", "Ignite.cs Score"),
    ("first time this run", "x rules.firstReactionMult (2)", "Ignite.cs Score"),
    ("chain", "x chain step (1, 2, 3, ...); Heavy aspect on the hub +1; Resonant Slab +1", "Ignite.cs Score"),
    ("catalysts", "each held catalyst in turn, see the Catalysts tab", "Ignite.cs Score"),
    ("hub aspect", "x HubMult of the hub tile (Doubled x2, Volatile x3)", "Ignite.cs Score"),
    ("event", "x3 on the first reaction of the depth after A Keeper's Furnace", "Ignite.cs Score"),
    ("flat bonus", "Grain of Gold, Quiet Bench, Seed aspect: added after the multipliers", "Ignite.cs Score"),
    ("cap", "never negative, never above MaxReactionPotency (hard rule H1)", "Ignite.cs Saturate"),
    ("depth target", "depthTargets for the first depths, then x targetGrowth each depth (whole thousandths, floor); last depth 0", "ContentDb.Targets"),
    ("clearing", "potency reaches the target within the depth's trials; then a catalyst offer", "RunState"),
    ("win", "making any WorldSeed wins at once; depth 100 without one loses", "RunState"),
]


def targets(data):
    """The target of every depth, as ContentDb.Targets computes it (whole thousandths, saturating); the last depth asks 0."""
    final = len(data["depthNames"])
    listed = data["depthTargets"]
    permille = round(data["targetGrowth"] * 1000)
    out = {}
    for d in range(1, final):
        if d <= len(listed):
            out[d] = listed[d - 1]
        else:
            prev = out[d - 1]
            out[d] = LONG_MAX if prev > LONG_MAX // permille else prev * permille // 1000
    out[final] = 0
    return out


def ops(items):
    return "; ".join(
        " ".join(str(v) for v in (g["op"], g["arg"], g["amount"] or "", g["amount2"] or "") if v != "") for g in items
    )


def event_chance(rules, depth, weight, none):
    """As RunStart.DrawEvent: with a cadence an event comes only at its multiples, and then always; else against noEventWeight."""
    if not weight:
        return 0
    every = rules.get("eventEvery", 0)
    if every > 1:
        return 1 if depth % every == 0 else 0
    return round(weight / (weight + none), 2)


def floor_text(row):
    parts = [f"inputs >= {row['minInput']}" if row["minInput"] else "", "no starter" if row["noStarter"] else "",
             f"one input >= {row['needOne']}" if row["needOne"] else "", f"{row['minItems']}+ inputs" if row["minItems"] else ""]
    return f"{row['result']}: " + ", ".join(p for p in parts if p)


def tables(data, vi):
    rules = data["rules"]
    mats = {m["id"]: m for m in data["materials"]}
    potency = rules["potencyByTier"]

    def base(tier):
        return potency[max(0, min(tier, len(potency) - 1))]

    def name(i):
        return mats[i]["name"] if i in mats else i

    def items(recipe):
        return recipe["items"] or [recipe["a"], recipe["b"]]

    def rarity(m):
        return "Starter" if m["starter"] or m["tier"] == 0 else RARITY[m["tier"]]

    # fewest reactions needed to make each material from the starting ones
    steps = {m["id"]: 0 for m in data["materials"] if m["tier"] == 0}
    grew = True
    while grew:
        grew = False
        for r in data["recipes"]:
            if all(i in steps for i in items(r)):
                c = 1 + sum(steps[i] for i in items(r))
                if c < steps.get(r["result"], 10**9):
                    steps[r["result"]] = c
                    grew = True

    made, used = {}, {}
    for r in data["recipes"]:
        made.setdefault(r["result"], []).append(" + ".join(name(i) for i in items(r)))
        for i in items(r):
            used.setdefault(i, []).append(name(r["result"]))

    materials = [["id", "name", "kind", "tier", "rarity", "base_potency", "reaction_index", "starter", "locked",
                  "unlock_bucket", "is_worldseed", "recipes_making", "recipes_using", "min_reactions_from_starters",
                  "glow", "made_by", "used_in"]]
    for m in sorted(data["materials"], key=lambda m: (m["tier"], m["id"])):
        materials.append([m["id"], m["name"], m["kind"], m["tier"], rarity(m), base(m["tier"]), m["reactivity"],
                          m["starter"], m["locked"], m["rarity"] if m["locked"] else "", m["tier"] == 12,
                          len(made.get(m["id"], [])), len(used.get(m["id"], [])), steps.get(m["id"], ""), m["glow"],
                          " | ".join(made.get(m["id"], [])), " | ".join(sorted(set(used.get(m["id"], []))))])

    longest = max(len(items(r)) for r in data["recipes"])
    recipes = [["result_id", "result_name", "result_tier", "result_rarity", "base_potency", "score_no_catalyst",
                "inputs_count", "min_reaction_index", "lowest_input_tier", "lowest_input_rarity", "starters_in_recipe",
                "rarity_steps_below_result"]
               + [c for n in range(longest) for c in (f"input_{n + 1}_id", f"input_{n + 1}_name", f"input_{n + 1}_tier", f"input_{n + 1}_rarity")]]
    for r in sorted(data["recipes"], key=lambda r: (mats[r["result"]]["tier"], r["result"])):
        res = mats[r["result"]]
        ins = [mats[i] for i in items(r)]
        low = min(ins, key=lambda m: m["tier"])
        cells = [c for m in ins for c in (m["id"], m["name"], m["tier"], rarity(m))]
        recipes.append([res["id"], res["name"], res["tier"], rarity(res), base(res["tier"]),
                        base(res["tier"]) * (len(ins) - 1), len(ins), r["minReactivity"], low["tier"], rarity(low),
                        sum(m["tier"] == 0 for m in ins), RANK[rarity(res)] - RANK[rarity(low)]]
                       + cells + [""] * (4 * (longest - len(ins))))

    tiers = [["tier", "rarity", "stars", "base_potency", "growth_from_previous", "materials", "recipes"]]
    for t, p in enumerate(potency):
        tiers.append([t, "Starter" if t == 0 else RARITY[t], STARS.get(RARITY[t], "") if t else "", p,
                      round(p / potency[t - 1], 3) if t and potency[t - 1] else "",
                      sum(m["tier"] == t for m in data["materials"]),
                      sum(mats[r["result"]]["tier"] == t for r in data["recipes"])])

    w = {e["id"]: e["weight"] for e in data["events"]}
    depth = [["depth", "name_en", "name_vi", "target_potency", "growth_from_previous", "trials", "aspect_offer",
              "checkpoint", "events_eligible", "chance_of_an_event", "event_ids"]]
    t = targets(data)
    final = len(data["depthNames"])
    for d in range(1, final + 1):
        pool = [e["id"] for e in data["events"] if e["minDepth"] <= d <= e["maxDepth"]]
        depth.append([d, data["depthNames"][d - 1], vi.get(f"depth.{d}.name", ""), t[d],
                      round(t[d] / t[d - 1], 3) if d > 1 and t[d] else "",
                      rules["trialsFinalDepth"] if d == final else rules["trials"],
                      d in rules["aspectDepths"], d in rules.get("checkpointDepths", []), len(pool),
                      event_chance(rules, d, sum(w[e] for e in pool), data["noEventWeight"]),
                      " ".join(pool)])

    rule_rows = [["rule", "value"]]
    for k, v in rules.items():
        if k == "rarityFloor":
            v = "; ".join(map(floor_text, v))
        rule_rows.append([k, ", ".join(map(str, v)) if isinstance(v, list) else v])
    for k in ("targetGrowth", "noEventWeight", "ultimate"):
        rule_rows.append([k, round(data[k], 4) if k == "targetGrowth" else data[k]])

    catalysts = [["id", "name", "rarity", "locked", "group", "effect", "kind", "amount", "how_it_scores", "duration",
                  "text_en", "text_vi", "unlocked_by_goals"]]
    for c in data["catalysts"]:
        goals_for = [g["id"] for g in data["goals"] if g["rewardKind"] == "catalyst" and g["rewardRarity"] == c["rarity"]]
        unlock = "open from the start" if not c["locked"] else "random reward of: " + " ".join(goals_for)
        group, how = CATALYST_EFFECTS.get(c["effect"], ("", ""))
        catalysts.append([c["id"], c["name"], c["rarity"], c["locked"], group, c["effect"], c["kind"], c["amount"],
                          how.format(kind=c["kind"], amount=f"{c['amount']:g}", n=f"{c['amount'] or 1:g}", three=f"{c['amount'] or 3:g}"),
                          f"{c['depths']} depth(s)" if c.get("depths") else "whole run",
                          c["text"], vi.get(f"catalyst.{c['id']}.text", ""), unlock])

    aspects = [["id", "name", "group", "scope", "effect", "amount", "trade_off", "offered_at_depths", "duration",
                "text_en", "text_vi"]]
    for a in data["aspects"]:
        aspects.append([a["id"], a["name"], a["group"], a["scope"], a["effect"], a["amount"], a["tradeOff"],
                        " ".join(map(str, rules["aspectDepths"])), "whole run", a["text"], vi.get(f"aspect.{a['id']}.text", "")])

    events = [["id", "name_en", "name_vi", "type", "min_depth", "max_depth", "weight", "options", "text_en", "text_vi"]]
    options = [["event_id", "option", "label_en", "label_vi", "requires", "cost", "outcome_weight",
                "outcome_chance", "gain", "outcome_text_en"]]
    for e in data["events"]:
        events.append([e["id"], e["name"], vi.get(f"event.{e['id']}.name", ""), e["type"], e["minDepth"],
                       e["maxDepth"], e["weight"], len(e["options"]), e["text"], vi.get(f"event.{e['id']}.text", "")])
        for n, o in enumerate(e["options"]):
            total = sum(x["weight"] for x in o["outcomes"])
            for x in o["outcomes"]:
                options.append([e["id"], n + 1, o["label"], vi.get(f"event.{e['id']}.opt.{n}.label", ""),
                                o["requires"], ops(o["cost"]), x["weight"], round(x["weight"] / total, 2),
                                ops(x["gain"]), x["text"]])

    goals = [["id", "text_en", "text_vi", "stat", "target", "reward_kind", "reward_rarity", "bucket_items",
              "goals_sharing_bucket"]]
    for g in data["goals"]:
        pool = [m["id"] for m in data["materials"] if g["rewardKind"] == "starter" and m["locked"] and m["rarity"] == g["rewardRarity"]] \
            + [c["id"] for c in data["catalysts"] if g["rewardKind"] == "catalyst" and c["locked"] and c["rarity"] == g["rewardRarity"]]
        share = sum(x["rewardKind"] == g["rewardKind"] and x["rewardRarity"] == g["rewardRarity"] for x in data["goals"])
        goals.append([g["id"], g["text"], vi.get(f"goal.{g['id']}.text", ""), g["stat"], g["target"],
                      g["rewardKind"], g["rewardRarity"], " ".join(sorted(pool)), share])

    gaps = [["result_rarity", "lowest_input_rarity", "recipes"]]
    seen = {}
    for r in data["recipes"]:
        low = min((mats[i] for i in items(r)), key=lambda m: m["tier"])
        k = (rarity(mats[r["result"]]), rarity(low))
        seen[k] = seen.get(k, 0) + 1
    for (a, b), n in sorted(seen.items(), key=lambda x: (RANK[x[0][0]], RANK[x[0][1]])):
        gaps.append([a, b, n])

    formula = [["part", "rule", "source"]] + [list(x) for x in FORMULA]

    return [("Materials", materials), ("Recipes", recipes), ("Potency_by_Tier", tiers), ("Depths", depth),
            ("Rules", rule_rows), ("Catalysts", catalysts), ("Aspects", aspects), ("Events", events),
            ("Event_Options", options), ("Goals", goals), ("Recipe_Rarity_Gaps", gaps), ("Score_Formula", formula)]


def column(n):
    s = ""
    n += 1
    while n:
        n, r = divmod(n - 1, 26)
        s = chr(65 + r) + s
    return s


def sheet_xml(rows):
    widths = [min(60, max(len(str(r[i])) for r in rows) + 2) for i in range(len(rows[0]))]
    cols = "".join(f'<col min="{i + 1}" max="{i + 1}" width="{w}" customWidth="1"/>' for i, w in enumerate(widths))
    body = []
    for y, row in enumerate(rows):
        cells = []
        for x, v in enumerate(row):
            ref, style = f"{column(x)}{y + 1}", ' s="1"' if y == 0 else ""
            # Excel keeps 15 digits: a larger whole number goes in as text
            if isinstance(v, bool):
                cells.append(f'<c r="{ref}" t="b"{style}><v>{int(v)}</v></c>')
            elif isinstance(v, (int, float)) and abs(v) < 10**15:
                cells.append(f'<c r="{ref}"{style}><v>{v}</v></c>')
            else:
                cells.append(f'<c r="{ref}" t="inlineStr"{style}><is><t xml:space="preserve">{escape(str(v))}</t></is></c>')
        body.append(f'<row r="{y + 1}">{"".join(cells)}</row>')
    return ('<?xml version="1.0" encoding="UTF-8"?><worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">'
            '<sheetViews><sheetView workbookViewId="0"><pane ySplit="1" topLeftCell="A2" activePane="bottomLeft" state="frozen"/></sheetView></sheetViews>'
            f'<cols>{cols}</cols><sheetData>{"".join(body)}</sheetData>'
            f'<autoFilter ref="A1:{column(len(rows[0]) - 1)}{len(rows)}"/></worksheet>')


def write_xlsx(path, sheets):
    main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
    rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships"
    pkg = "http://schemas.openxmlformats.org/package/2006/relationships"
    ct = "application/vnd.openxmlformats-officedocument.spreadsheetml"
    n = range(1, len(sheets) + 1)
    files = {
        "[Content_Types].xml": '<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">'
            '<Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>'
            '<Default Extension="xml" ContentType="application/xml"/>'
            f'<Override PartName="/xl/workbook.xml" ContentType="{ct}.sheet.main+xml"/>'
            f'<Override PartName="/xl/styles.xml" ContentType="{ct}.styles+xml"/>'
            + "".join(f'<Override PartName="/xl/worksheets/sheet{i}.xml" ContentType="{ct}.worksheet+xml"/>' for i in n)
            + "</Types>",
        "_rels/.rels": f'<Relationships xmlns="{pkg}"><Relationship Id="rId1" Type="{rel}/officeDocument" Target="xl/workbook.xml"/></Relationships>',
        "xl/workbook.xml": f'<workbook xmlns="{main}" xmlns:r="{rel}"><sheets>'
            + "".join(f'<sheet name="{name}" sheetId="{i}" r:id="rId{i}"/>' for i, (name, _) in zip(n, sheets))
            + "</sheets></workbook>",
        "xl/_rels/workbook.xml.rels": f'<Relationships xmlns="{pkg}">'
            + "".join(f'<Relationship Id="rId{i}" Type="{rel}/worksheet" Target="worksheets/sheet{i}.xml"/>' for i in n)
            + f'<Relationship Id="rId{len(sheets) + 1}" Type="{rel}/styles" Target="styles.xml"/></Relationships>',
        "xl/styles.xml": f'<styleSheet xmlns="{main}"><fonts count="2"><font/><font><b/></font></fonts>'
            '<fills count="2"><fill><patternFill patternType="none"/></fill><fill><patternFill patternType="gray125"/></fill></fills>'
            '<borders count="1"><border/></borders><cellStyleXfs count="1"><xf/></cellStyleXfs>'
            '<cellXfs count="2"><xf/><xf fontId="1" applyFont="1"/></cellXfs></styleSheet>',
    }
    for i, (_, rows) in zip(n, sheets):
        files[f"xl/worksheets/sheet{i}.xml"] = sheet_xml(rows)
    with zipfile.ZipFile(path, "w", zipfile.ZIP_DEFLATED) as z:
        for name, text in files.items():
            info = zipfile.ZipInfo(name, (2026, 1, 1, 0, 0, 0))     # fixed time: the same content gives the same bytes
            info.compress_type = zipfile.ZIP_DEFLATED
            z.writestr(info, text)


def main():
    data = json.loads(SNAPSHOT.read_text(encoding="utf-8"))
    vi = {e["key"]: e["text"] for e in json.loads(LANG_VI.read_text(encoding="utf-8"))["entries"]}
    sheets = tables(data, vi)
    (OUT / "csv").mkdir(parents=True, exist_ok=True)
    write_xlsx(OUT / "athanor-data.xlsx", sheets)
    for name, rows in sheets:
        with open(OUT / "csv" / f"{name}.csv", "w", newline="", encoding="utf-8") as f:
            csv.writer(f, lineterminator="\n").writerows(rows)
        print(f"{name}: {len(rows) - 1} rows")


if __name__ == "__main__":
    main()
