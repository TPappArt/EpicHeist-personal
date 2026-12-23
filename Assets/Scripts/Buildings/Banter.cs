using System.Collections;
using UnityEngine;

/// <summary>Decides who says something during a job, and when. The words are in BanterLines.</summary>
public class Banter : MonoBehaviour
{
    private const float hearing = 6.5f, sight = 10f;

    private SleepyManScript[] guards = new SleepyManScript[0];
    private Transform player, van;
    private float nextDriverLine, nextGuardLine;
    private bool saidHurry, warnedAboutNoise, saidDone, wasCarrying;
    private int job;

    private IEnumerator Start()
    {
        job = DataManager.Instance.ReturnCurrentLevelIndex();
        player = GameManager.Instance.PlayerScript.transform;
        van = FindObjectOfType<DeliverObjTrigger>().transform;

        GameManager.OnCameraAndMotionAlerted += OnAlarm;
        GameManager.OnObjectiveAccomplishedEvent += OnGoalReached;

        // Guards are put in place by the level first.
        yield return null;
        guards = FindObjectsOfType<SleepyManScript>();
        nextGuardLine = 4f;
    }

    private void Update()
    {
        if (!GameManager.Instance.IsInGameplay)
            return;

        nextDriverLine -= Time.deltaTime;
        nextGuardLine -= Time.deltaTime;

        if (!saidHurry)
        {
            saidHurry = true;
            Driver(BanterLines.Start(job), 3.4f);
            return;
        }

        if (GameManager.Instance.CopsArrivingTimer)
            return;

        bool isCarrying = GameManager.Instance.PlayerScript.IsCarrying;

        if (isCarrying && !wasCarrying && Random.value < 0.3f)
            Speech.Say(player, BanterLines.Pick(BanterLines.Lifting), 1.5f);

        wasCarrying = isCarrying;

        if (!warnedAboutNoise && GameManager.Instance.NoiseLevel > 0.6f)
        {
            warnedAboutNoise = true;
            Driver(BanterLines.Pick(BanterLines.TooLoud), 2.8f);
        }
        else if (nextDriverLine <= 0f)
        {
            Driver(BanterLines.Pick(Crew.IsFree ? BanterLines.FingersWaiting : BanterLines.VinnieWaiting), 3f);
        }

        if (nextGuardLine <= 0f)
            Mutter();
    }

    private void Driver(string line, float seconds)
    {
        Speech.Say(van, line, seconds, 2.6f);
        nextDriverLine = Random.Range(24f, 40f);
    }

    private void Mutter()
    {
        nextGuardLine = Random.Range(5f, 9f);
        SleepyManScript guard = Nearest(hearing);

        if (guard != null)
            Speech.Say(guard.transform, BanterLines.Pick(BanterLines.Muttering(guard.Look)), 2.4f, 2.15f);
    }

    private SleepyManScript Nearest(float reach)
    {
        SleepyManScript nearest = null;

        foreach (SleepyManScript guard in guards)
        {
            Vector3 apart = guard.transform.position - player.position;

            // Nobody talks through the ceiling.
            if (Mathf.Abs(apart.y) > 1f || apart.magnitude > reach)
                continue;

            nearest = guard;
            reach = apart.magnitude;
        }

        return nearest;
    }

    private void OnAlarm()
    {
        warnedAboutNoise = true;
        SleepyManScript guard = Nearest(sight);

        if (guard != null)
            Speech.Shout(guard.transform, BanterLines.Pick(BanterLines.Shouting(guard.Look)), 2.2f, 2.15f);

        Speech.Say(player, BanterLines.Pick(BanterLines.Caught), 1.6f);
        Driver(BanterLines.Pick(Crew.IsFree ? BanterLines.FingersCops : BanterLines.VinnieCops), 3f);
    }

    private void OnGoalReached()
    {
        if (saidDone || GameManager.Instance.CopsArrivingTimer)
            return;

        saidDone = true;
        Driver(BanterLines.Pick(BanterLines.GoalReached), 3f);
    }
}
