namespace OceanRush
{
    // Career-off PlayCourse uses profile.world as a WaveStyle. 3 and 4 are not styles.
    public static class WorldWave
    {
        public static WaveStyle Of(int world)
        {
            if((uint)world<=2) return (WaveStyle)world;
            if(world==3) return WaveStyle.Steep;
            return WaveStyle.Rolling;
        }
    }
}
