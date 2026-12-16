// Browser hooks for the Game layer: vibration (Haptics.cs), tab visibility (AudioMute.cs) and saves (Save.cs).
mergeInto(LibraryManager.library, {
  // 1 on a touch device whose browser has navigator.vibrate (Android Chrome); 0 on desktop and iOS
  AthanorCanVibrate: function () {
    var touch = (navigator.maxTouchPoints || 0) > 0 && window.matchMedia && window.matchMedia('(pointer: coarse)').matches;
    return (typeof navigator.vibrate === 'function' && touch) ? 1 : 0;
  },
  AthanorVibrate: function (ms) {
    if (typeof navigator.vibrate === 'function') navigator.vibrate(ms);
  },
  // calls cb(1) when the tab is hidden and cb(0) when it is shown again
  AthanorWatchVisibility: function (cb) {
    document.addEventListener('visibilitychange', function () {
      {{{ makeDynCall('vi', 'cb') }}}(document.hidden ? 1 : 0);
    });
  },
  // Saves live in localStorage by key: PlayerPrefs' IndexedDB path hashes the page URL, which itch.io changes on every upload.
  // the stored string, or null when the key is not there
  AthanorStoreGet: function (key) {
    var v = null;
    try { v = localStorage.getItem(UTF8ToString(key)); } catch (e) {}
    if (v === null) return null;
    var size = lengthBytesUTF8(v) + 1, buf = _malloc(size);
    stringToUTF8(v, buf, size);
    return buf;
  },
  // localStorage throws in some private or storage-blocked iframes; Save.cs also writes PlayerPrefs for that case
  AthanorStoreSet: function (key, value) {
    try { localStorage.setItem(UTF8ToString(key), UTF8ToString(value)); } catch (e) {}
  },
  AthanorStoreDelete: function (key) {
    try { localStorage.removeItem(UTF8ToString(key)); } catch (e) {}
  }
});
