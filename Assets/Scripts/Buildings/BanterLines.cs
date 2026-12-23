using System.Collections.Generic;
using UnityEngine;

/// <summary>Everything people say in their speech bubbles.</summary>
public static class BanterLines
{
    private static readonly string[] fingersStart =
    {
        "I'll keep the engine on. Hurry!", "In and out. Like the dentist.", "I'm parked legally. Feels wrong.",
        "If anyone asks, we're plumbers.", "Take your time. No, wait. Don't.", "I'd come along, but I'm in the good seat."
    };

    private static readonly string[] vinnieStart =
    {
        "I'll wait here. My back hurts.", "Engine's on. Don't be long!", "I'm your manager. I manage the radio.",
        "Remember: quiet like a mouse.", "Bring me something nice!"
    };

    /// <summary>What the driver says at the start of jobs that are not like the others.</summary>
    private static readonly Dictionary<int, string> specialStart = new Dictionary<int, string>
    {
        { LevelCatalog.Prison, "Bring Fingers. Don't bring the warden." },
        { LevelCatalog.Bank, "I have an account here. Say hi." },
        { LevelCatalog.Castle, "That's a castle! Mind the crocodiles." },
        { LevelCatalog.PowerPlant, "If it glows, it's mine. Hurry!" },
        { LevelCatalog.Museum, "Tell the dinosaur I said hello." },
        { LevelCatalog.PoliceStation, "I'll park around the corner. Far around." }
    };

    public static readonly string[] FingersWaiting =
    {
        "Still here. Still parked.", "I found gum under the seat!", "Do you need a hand? I have two.", "This song is my song!",
        "Is it cold in there?", "I named the van. She's Brenda.", "Psst! Any snacks in there?", "Five more minutes, then ten more.",
        "I could have opened that door.", "A cat is judging me."
    };

    public static readonly string[] VinnieWaiting =
    {
        "Are you done yet?", "I ate your sandwich.", "How hard can it be?", "Can you see a bathroom?",
        "Grandma would be faster!", "Ten percent, remember!"
    };

    public static readonly string[] TooLoud = { "Shhh! I can hear you from here!", "Is that a marching band?", "Softer! Think of pillows!", "Lift it, don't drag it!" };
    public static readonly string[] FingersCops = { "Sirens! Move, move, move!", "Cops! Get in the van!", "I'm not going back in there!", "Run like I did in '87!" };
    public static readonly string[] VinnieCops = { "Cops! Run!", "I don't know you! But hurry!", "Sirens! Leave the sofa!" };
    public static readonly string[] GoalReached = { "That's all we need. Get in!", "Jackpot! Let's go!", "Beautiful! Hop in, or grab more." };
    public static readonly string[] Caught = { "Uh-oh!", "Pizza delivery?", "I can explain!", "Eek!", "Wrong house, sorry!" };
    public static readonly string[] Lifting = { "Oof!", "My poor back!", "Come here, you!", "Heavier than it looks!", "Mine now!", "Shiny!" };

    private static readonly string[] oldMuttering = { "Zzz...", "Zzz... not the teapot...", "Zzz... five more minutes...", "Who moved the stairs?", "Zzz... good doggy...", "Mumble mumble" };
    private static readonly string[] guardMuttering = { "Quiet night. Too quiet.", "La la la...", "My feet hurt.", "Was that a mouse?", "Is it Friday yet?", "I love my torch." };
    private static readonly string[] gangMuttering = { "Boss wants his pie.", "Nobody steals from us!", "I look good in this hat.", "Who ate my donut?", "Crime is so much walking." };
    private static readonly string[] workerMuttering = { "Is it supposed to hum?", "Green light is good. I think.", "Where's my sandwich?", "Do I glow? I feel glowy." };

    private static readonly string[] oldShouting = { "×@£!#", "My slippers! $%&!", "BURGLAR! ×#@!", "Off my carpet! £×!" };
    private static readonly string[] guardShouting = { "HEY! ×@£!", "STOP! $#&%!", "×@#!&£!", "HALT! Or I'll run!" };
    private static readonly string[] gangShouting = { "×@£&#!!", "GET 'EM! $%×!", "You WHAT?! #@£!" };
    private static readonly string[] workerShouting = { "No helmet?! ×@£!", "HEY! #$%&!", "Intruder! ×£@!" };

    private static string lastLine;

    public static string Start(int job)
    {
        string line;

        if (specialStart.TryGetValue(job, out line))
            return line;

        return Pick(Crew.IsFree ? fingersStart : vinnieStart);
    }

    public static string[] Muttering(GuardLook look)
    {
        switch (look)
        {
            case GuardLook.Uniform: return guardMuttering;
            case GuardLook.Gang: return gangMuttering;
            case GuardLook.Worker: return workerMuttering;
            default: return oldMuttering;
        }
    }

    public static string[] Shouting(GuardLook look)
    {
        switch (look)
        {
            case GuardLook.Uniform: return guardShouting;
            case GuardLook.Gang: return gangShouting;
            case GuardLook.Worker: return workerShouting;
            default: return oldShouting;
        }
    }

    /// <summary>Any of the lines, but never the same one twice in a row.</summary>
    public static string Pick(string[] lines)
    {
        string line;

        do
            line = lines[Random.Range(0, lines.Length)];
        while (line == lastLine && lines.Length > 1);

        lastLine = line;
        return line;
    }
}
