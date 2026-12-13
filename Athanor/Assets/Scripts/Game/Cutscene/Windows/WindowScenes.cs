namespace Athanor.Game
{
    /// <summary>
    /// The 25 scenes of the workshop window, one per depth name of depths 1 to 25 (<see cref="DepthLook.Scene"/> maps the deeper ones), ported
    /// line by line from the approved mock (SecondBrain, visual-2026-12/windows.js). Each moves all the time and has one rare event.
    /// </summary>
    public static partial class WindowScenes
    {
        /// <summary>Draws one frame: t is the clock in seconds, e the seconds since the rare event began.</summary>
        public delegate void Frame(WindowCanvas c, double t, double e);

        /// <summary>A scene: the light it throws into the room (0xRRGGBB), the colour of the dust there, and its picture.</summary>
        public readonly struct Scene
        {
            public readonly int Tint, Air;
            public readonly Frame Draw;
            public Scene(int tint, int air, Frame draw) { Tint = tint; Air = air; Draw = draw; }
        }

        /// <summary>Scene 1 is at index 0.</summary>
        public static readonly Scene[] All =
        {
            new Scene(0xb9c4ff, 0xc9d3ff, CellarMoon), new Scene(0x7fe0d8, 0x8fe6e0, Waterfall), new Scene(0xffb056, 0xffc873, AmberHeart),
            new Scene(0x9be36a, 0xc8ff8a, Roots), new Scene(0xb08cff, 0xd8c4ff, SeedSky), new Scene(0xffb27a, 0xffd0a0, TorchGallery),
            new Scene(0x8fd68a, 0xd8ff9a, MossSteps), new Scene(0xffd0e6, 0xfff0f8, SaltSeam), new Scene(0x9cc8ff, 0xeaf4ff, ColdHearth),
            new Scene(0xa8b4ff, 0xd0d8ff, Landing), new Scene(0x8ad8c0, 0xc0ffe8, GiantsBench), new Scene(0xff9a6a, 0xffb890, AshDoor),
            new Scene(0xffcf7a, 0xffe0a0, LanternWell), new Scene(0xc8a0ff, 0xe0ccff, HollowShelf), new Scene(0x8ac0ff, 0xc0e0ff, BlackLake),
            new Scene(0xff9048, 0xffc080, OldKiln), new Scene(0xd8c8ff, 0xefe6ff, BoneStair), new Scene(0xffba90, 0xffdcc0, ClayRooms),
            new Scene(0xb4d890, 0xe8ffc0, DimOrchard), new Scene(0xffa870, 0xffd0a8, CopperVein), new Scene(0xe0b088, 0xf4d8b8, SleepingBellows),
            new Scene(0x6af0b0, 0xa0ffd0, GreenDark), new Scene(0xffe0a0, 0xfff0c8, MendedWall), new Scene(0x70c8ff, 0xb0e8ff, GlassCistern),
            new Scene(0xd0c8b8, 0xfff0d0, HangingTools),
        };
    }
}
