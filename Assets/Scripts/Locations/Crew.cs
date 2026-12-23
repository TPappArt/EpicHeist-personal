/// <summary>
/// Fingers Finnegan, freed from the prison. He lives in the hideout, and each of his three
/// upgrades teaches him a skill that helps on every job from then on.
/// </summary>
public static class Crew
{
    public const string Name = "Fingers";

    /// <summary>The numbers are stored in saves.</summary>
    public enum Skill { Safecracker = 0, Lookout = 1, Driver = 2 }

    public class Upgrade
    {
        public Skill Skill;
        public string Title;
        public string Text;
        public int Price;
    }

    public static readonly Upgrade[] Upgrades =
    {
        new Upgrade { Skill = Skill.Lookout, Title = "Lookout", Text = "Counts the guards and cameras before a job and marks where the guards walk.", Price = 400 },
        new Upgrade { Skill = Skill.Safecracker, Title = "Safecracker", Text = "Opens the bank vault and Sal's treasury.", Price = 700 },
        new Upgrade { Skill = Skill.Driver, Title = "Getaway driver", Text = "Saves you once per job when the cops arrive.", Price = 1000 }
    };

    // Seconds without cameras, extra silence and extra seconds until the cops arrive, in
    // return for the side jobs. LocationCatalog describes them to the player.
    private const float cameraRest = 20f, raptorWalk = 0.2f, hatTime = 6f;

    public static float CameraRest { get { return Did(LevelCatalog.PowerPlant) ? cameraRest : 0f; } }
    public static float ExtraSilence { get { return Did(LevelCatalog.Museum) ? raptorWalk : 0f; } }
    public static float ExtraEscapeTime { get { return Did(LevelCatalog.PoliceStation) ? hatTime : 0f; } }

    private static bool Did(int sideJob)
    {
        return IsFree && Data.JobWins[sideJob] > 0;
    }

    private static DataManager.GlobalData Data { get { return DataManager.Instance.CurrentGlobalData; } }

    public static bool IsFree { get { return Data.CrewFreed == 1; } }

    public static bool Has(Skill skill)
    {
        return IsFree && (Data.CrewSkills & (1 << (int)skill)) != 0;
    }

    public static void Teach(Skill skill)
    {
        Data.CrewSkills |= 1 << (int)skill;
    }
}
