/// <summary>The story card shown before each level.</summary>
public static class StoryCatalog
{
    public class Card
    {
        public string Title;
        public string Text;

        public Card(string title, string text)
        {
            Title = title;
            Text = text;
        }
    }

    private static readonly Card[] cards =
    {
        new Card("The Phone Call", "Cousin Vinnie lost Grandma's painting to Big Sal in a card game. Now you have to fix it. Start small: practice on a painting nobody will miss."),
        new Card("Beginner's Luck", "Vinnie found a van and calls himself your manager. He gets ten percent. Take any three things, and maybe look for a new hat."),
        new Card("Out of Coffee", "Vinnie wants to open a cafe as a cover. The cafe has no kitchen. This house has a lovely kitchen."),
        new Card("The Safe Bet", "Sal wants cash before he will even talk. There is a safe in the back office. It is heavy, so no dancing."),
        new Card("Groovy", "A buyer called Disco Dave pays double for lava lamps. Do not ask why. Vinnie asked why, and it took two hours."),
        new Card("Movie Night", "Sal says the painting hangs in his private cinema. Vinnie needs a TV and speakers to study cinemas. Sure he does."),
        new Card("Diamonds and Dust", "Sal only sells to people with style. Four necklaces should do it. And take the ATM, because style is expensive."),
        new Card("Wrong House", "Sal's old partner keeps two paintings. One might be Grandma's. He walks in his sleep, so stay out of his way."),
        new Card("Turn It Up", "Both paintings were fakes! Sal is having a party tonight. No stereo and no speakers means no party, and one angry Sal."),
        new Card("Cooking the Books", "Sal's accountant knows where everything is hidden. Borrow the computer. Borrow the safe too, he has a spare."),
        new Card("Prime Time", "Sal's nephew saw your van and told the evening news. Nobody can watch the news without a television. Take both."),
        new Card("A Girl's Best Friend", "The accountant's files lead to a jeweller who works for Sal. Empty the cases, then ring up the cash register. All of it."),
        new Card("Cold Case", "Sal's chef hides the house keys in the fridge. Which part of the fridge? Vinnie forgot. Bring the whole fridge."),
        new Card("Tea for Two", "The alarm code is written under an antique teapot. Dave also called. He wants one more lava lamp. He always does."),
        new Card("The Wrong Grandma", "Sal's town house, two safes and one painting. The note on the back says: nice try, the real one is in my castle."),
        new Card("Making a Withdrawal", "Vinnie opened a savings account to look around. The bank closed it. The big door needs somebody who is good with locks."),
        new Card("Fingers", "Fingers Finnegan can open any lock except his own. The key is in the warden's office. Walk him to the van."),
        new Card("Grandma's Painting", "Three floors, tired guards, one Grandma. She hangs upstairs. Take the crown too, Vinnie always wanted one.")
    };

    /// <summary>Shown when the story is over and the levels repeat.</summary>
    private static readonly Card encore = new Card("One More Job",
        "Grandma has her painting back. Vinnie has a new card game on Friday. You had better keep the van warm.");

    private static int lastShown = -1;

    /// <summary>
    /// Returns the card for a level that was not won before, or null if it was already shown
    /// for this visit. The encore comes once after the last job is done.
    /// </summary>
    public static Card Next(int level)
    {
        int[] wins = DataManager.Instance.CurrentGlobalData.JobWins;
        bool isEncore = wins[level] > 0 && wins[LevelCatalog.Castle] > 0;
        int number = isEncore ? cards.Length : level;

        if (number == lastShown || (wins[level] > 0 && !isEncore) || lastShown == cards.Length)
            return null;

        lastShown = number;
        return isEncore ? encore : cards[level];
    }
}
