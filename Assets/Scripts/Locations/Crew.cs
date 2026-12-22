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
