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
        new Card("Grandma's Painting", "Three floors, tired guards, one Grandma. She hangs upstairs. Take the crown too, Vinnie always wanted one."),
        new Card("Flat 2B", "A band rehearses in flat 2B every night. The whole block gave Vinnie money to make it stop. Take the guitar. And the laptop with the demo."),
        new Card("The Gnome Keeper", "The caretaker took everybody's garden gnomes hostage. He walks around all night, muttering. Bring two of them home."),
        new Card("Something Fishy", "A banker on the top floor talks to his fish. The fish knows the bank's alarm code. Bring the fish. Vinnie speaks a little fish."),
        new Card("The Big Cheese", "Vinnie promised a fondue to forty people. Two wheels should do. Pay at the till. By which I mean, take the till."),
        new Card("Encore", "The band from 2B bought new guitars. The block paid Vinnie again. While you are there: he has always wanted an arcade machine."),
        new Card("A Very Big Rock", "The jewellery store at the end of the street has one diamond, two cameras and a guard with new shoes. You hear the shoes before you see him."),
        new Card("Move Fast, Take Things", "A start-up that makes an app for finding your own phone. Their servers know where Sal shops. Take two servers, they have a cloud."),
        new Card("The Small Print", "Sal's lawyers keep his secrets in briefcases. Nobody knows which ones. Take three and act like you have a meeting."),
        new Card("Top Floor", "Sal's company has three floors and two golden statues of its own boss. Modest man. Remember: gold is loud when you drop it."),
        new Card("Iron Mabel", "The first gang. Mabel fixes bikes and breaks everything else. Ride off with one of hers, and take the petrol money."),
        new Card("Lucky Lou", "The second gang. Lou never lost a game, because the table is crooked. Fine. We take the table."),
        new Card("Big Tuna", "The last gang before Sal. Big Tuna has a harbour, a shark on the wall and a golden statue of himself. The fish come with us."),
        new Card("Night Light", "Fingers cannot sleep in the dark. Normal people buy a lamp. Fingers knows a power plant. Get the glowing rod. Do not lick it."),
        new Card("Bad to the Bone", "Fingers insists a dinosaur owes him twenty dollars. Bring the skull, so they can talk it over. We try not to ask questions."),
        new Card("The Lucky Hat", "The police have kept Fingers' lucky hat since 1987. It is in the evidence room, inside the police station. With the police.")
    };

    /// <summary>Shown when the story is over and the levels repeat.</summary>
    private static readonly Card encore = new Card("One More Job",
        "Grandma has her painting back. Vinnie has a new card game on Friday. You had better keep the van warm.");

    public static string TitleOf(int job)
    {
        return cards[job].Title;
    }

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
