/// <summary>
/// The story of Big Sal and Grandma's painting. Every job has a card that is shown before it,
/// and a talk in the hideout after it was done for the first time. Until Fingers is free the
/// talks are the player's own thoughts. Some moments also have a comic, see comic.js.
/// </summary>
public static class StoryCatalog
{
    public class Card
    {
        public readonly string Title;
        public readonly string Text;
        /// <summary>
        /// What is said afterwards. The first letter says who talks: Y is the player,
        /// F Fingers, V Vinnie, S Big Sal and G Grandma.
        /// </summary>
        public readonly string[] After;

        public Card(string title, string text, params string[] after)
        {
            Title = title;
            Text = text;
            After = after;
        }
    }

    // In the order of the levels, not of the story; that one is in LocationCatalog.
    private static readonly Card[] cards =
    {
        // 0
        new Card("The Phone Call",
            "Cousin Vinnie lost Grandma's painting to Big Sal in a card game. Sal wants money for it. So tonight you learn how to rob a house. Take one painting nobody will miss.",
            "Y My first job. My knees are still shaking. That was... fun?",
            "Y Grandma's painting hung over her sofa for fifty years. Now Big Sal has it, up in his castle on the hill.",
            "Y I'll earn the money, buy it back and be home by Friday. Easy."),
        // 1
        new Card("Beginner's Luck",
            "Sal wants 500 for the painting. Vinnie found a van and calls himself your manager. Take any three things. And maybe look for a new hat.",
            "Y Three things, one van, zero cops. I could get used to this.",
            "Y Everybody in this street owes money to Sal. Funny, how one man wins every single card game in town."),
        // 2
        new Card("Out of Coffee",
            "One more house and you have Sal's 500. Vinnie wants to open a cafe one day. The cafe has no kitchen. This house has a lovely kitchen.",
            "Y So the painting is a fake. Sal took our money and gave us wet paint.",
            "Y Fine. No more paying. If Sal won't sell Grandma, I'll go up there and take her.",
            "Y But that castle has walls, guards and locks. I need to know everything about Big Sal. He owns the Birchwood Flats. I'll start there."),
        // 3
        new Card("The Safe Bet",
            "Sal's rent money sleeps in a safe in the back office. Tomorrow it goes up to the castle. It is heavy, so no dancing.",
            "Y There was a note in the safe. 'Dear thief, I count my money every night. Love, Sal.'",
            "Y He knows somebody is out here. He just doesn't know it's me. Yet."),
        // 4
        new Card("Groovy",
            "Disco Dave used to deal the cards at Sal's table. He will talk, but only for two lava lamps. Do not ask why. Vinnie asked why, and it took two hours.",
            "Y Dave talked. Sal's cards are marked, every one of them. Vinnie never had a chance.",
            "Y And the lock builder has a name: Fingers Finnegan. He can open any lock in the world. Except his own."),
        // 5
        new Card("Movie Night",
            "Sal's guards watch the castle cameras in a little cinema. Take the television and the speakers, and we get to see what they see.",
            "Y I can see every room. Three floors. There she is, on the top one!",
            "F How does she look?",
            "Y Like she's winning."),
        // 6
        new Card("Diamonds and Dust",
            "Somebody turns Sal's dirty money into necklaces. Take four, so we can look at them. And take the cash machine, because looking is expensive.",
            "Y All four necklaces are fake.",
            "F Fake necklaces, fake painting. Same paint, same tiny S in the corner.",
            "Y So Sal has a forger.",
            "F And the forger has an address."),
        // 7
        new Card("Wrong House",
            "Sal's old partner was there when Sal got the castle. Two paintings hang on the wall, one might be Grandma's. The partner walks in his sleep, so stay out of his way.",
            "Y Both fake. That makes twelve.",
            "F But he talks in his sleep! He said: 'Never play cards with Rosie.'",
            "Y Rosie? That's my grandma's name.",
            "F Hold on. Your grandma plays CARDS?"),
        // 8
        new Card("Turn It Up",
            "Sal throws a party for his gangs tonight, so they stay friends. No stereo and no speakers means no party, and a lot of awkward silence.",
            "F No music. So the gangs had to talk to each other.",
            "Y And?",
            "F Turns out, Sal told every one of them that they are his favourite.",
            "Y Oh no.",
            "F Oh YES."),
        // 9
        new Card("Cooking the Books",
            "Sal's accountant writes down everything Sal owns. Borrow the computer. Borrow the safe too, he has a spare.",
            "Y It's all in here. The flats, the shops, the bank. He has papers for everything.",
            "F Everything but one. Look. No paper for the castle.",
            "Y Maybe he lost it?",
            "F You lose keys. You lose socks. You don't lose a castle."),
        // 10
        new Card("Prime Time",
            "Sal owns the evening news. Tonight they show your face to the whole city, again and again. Nobody can watch it without a television. Take both.",
            "Y They drew me with a huge nose.",
            "F It's a good likeness.",
            "F Did you see who pays the reward? First City Bank. Sal keeps something in there, and he's scared about it."),
        // 11
        new Card("A Girl's Best Friend",
            "Sal's forger makes fake jewels by day and fake grandmas by night. Empty the glass cases, then ring up the cash register. All of it.",
            "Y There were nine of her in the cellar. Nine Grandmas!",
            "F Nine? Why would anybody need nine?",
            "Y Whoever comes looking for her should always find the wrong one.",
            "F Nobody does that for a painting. There's something about her he's not telling."),
        // 12
        new Card("Cold Case",
            "Sal's chef lives over the shops. He knows who comes to dinner on Sundays, and he writes everything on his fridge. Bring the whole fridge.",
            "F Here! 'Sunday. One steak for Mr. Sal. One steak for the lady in the painting.'",
            "Y He has dinner with my grandma's PAINTING?",
            "F That's not the weird part. He plays cards with her. The chef says she wins."),
        // 13
        new Card("Tea for Two",
            "Sal's secretary writes every number on the bottom of her teapot. Dave also called. He wants one more lava lamp. He always does.",
            "F Here it is, under the teapot! 'Bank. Box 1974.'",
            "Y 1974. That's the year Sal moved into the castle.",
            "F And nobody ever found out how he got it."),
        // 14
        new Card("The Wrong Grandma",
            "Sal's town house. Two safes, one painting, and it looks just like her. Almost too much like her. Better take it, to be sure.",
            "Y Fake. Number thirteen. There's a note on the back: 'Nice try. The real one is in my castle.'",
            "F He just TELLS us? What an idiot.",
            "Y I think he's lonely.",
            "F He's lonely AND an idiot."),
        // 15
        new Card("Making a Withdrawal",
            "Whatever Sal is afraid of, it's in box 1974, behind the big round door. The door needs somebody who is good with locks. Luckily, you know somebody.",
            "Y She won it. My grandma won the castle in a card game.",
            "F And hid the deed behind her own portrait! That woman is my hero.",
            "Y That's why he cheated Vinnie. He wanted the deed, and he still doesn't know where it is.",
            "F He has dinner with it every Sunday!",
            "Y So we're not stealing a painting any more. We're taking back a castle.",
            "F Three gangs guard the road up there. I'll warm up the van."),
        // 16
        new Card("Fingers",
            "Fingers Finnegan built the locks of Sal's castle, and Sal put him in here so he can't tell. The key is in the warden's office. Walk him to the van.",
            "F So this is the hideout? I love it. It smells like my uncle.",
            "Y You really built the locks in Sal's castle?",
            "F Every single one. He paid me with five years in cell three.",
            "Y Can you open them again?",
            "F Give me some practice. And tools. And a sandwich.",
            "F But listen. The whole city works for Sal. First we take away his shops. Then his money. Then his gangs. Then we knock."),
        // 17
        new Card("Grandma's Painting",
            "Three floors, tired guards, one Grandma. She hangs upstairs, and the deed to the castle hangs behind her. Take the crown too. It'll suit her.",
            "G Fifty years I waited for somebody in this family to look behind that frame.",
            "Y Grandma! Why didn't you just tell us?",
            "G You never asked. You only ever asked for cookies.",
            "F And what about Sal, ma'am?",
            "G He does my dishes. He is really very good at it.",
            "V Guys? I met some nice people. There's a card game on Friday...",
            "Y Vinnie. NO."),
        // 18
        new Card("Flat 2B",
            "Big Sal owns the Birchwood Flats. He lets a band rehearse in 2B until the neighbours move out. Take the guitar. And the laptop: Sal's rent list is on it.",
            "Y The rent list. Everybody pays Sal double. Students, old people, a man with eleven cats.",
            "Y He doesn't just cheat at cards. He squeezes the whole town."),
        // 19
        new Card("The Gnome Keeper",
            "Sal's caretaker took everybody's garden gnomes. As a deposit, he says. He walks around all night, muttering. Bring two of them home.",
            "Y The gnomes are home. Mrs. Birch cried, and then she gave me soup.",
            "Y She told me about a man who built all the locks in Sal's castle. When he asked for his pay, Sal had him locked up.",
            "Y A man who can open that castle. Where do I find him?"),
        // 20
        new Card("Something Fishy",
            "Sal's banker lives on the top floor and tells his fish everything. The fish knows where Fingers is. Bring the fish. Vinnie speaks a little fish.",
            "Y The fish said nothing. But there was a visitor's pass stuck to the tank. Riverside Prison, cell three.",
            "Y So now I'm breaking people out of prison. Grandma, I can explain."),
        // 21
        new Card("The Big Cheese",
            "Every shop in Market Street pays Sal for protection. From whom? From Sal. Take two wheels of his cheese. Pay at the till. By which I mean, take the till.",
            "F This cheese was for Sal's Sunday dinner.",
            "Y What will he do without it?",
            "F Crackers. Just crackers. It'll break him."),
        // 22
        new Card("Encore",
            "The band from 2B plays Sal's birthday song in the music shop, all day long. No guitars, no song. Fingers also wants the arcade machine. For the plan.",
            "Y What does the arcade machine do in the plan?",
            "F Player two.",
            "F And look what was behind it! A list. Everybody who pays Sal. At the bottom it says: 'Dinner on Sunday, table for two.'",
            "Y Two? Sal lives alone."),
        // 23
        new Card("A Very Big Rock",
            "The jewellery store is the pride of Market Street, and it belongs to Sal. One diamond, two cameras and a guard with squeaky shoes. This one he will notice.",
            "S Hello, little thief. That was MY diamond.",
            "Y How did you get this number?",
            "S It's on your van. In very big letters.",
            "F VINNIE!",
            "S Come near my castle and you'll wash my dishes until you are ninety.",
            "Y He hung up. He sounded worried.",
            "F Good. His office is Downtown. Let's worry him some more."),
        // 24
        new Card("Move Fast, Take Things",
            "Sal has an office now. And an app. It tells him who can't pay the rent. The app lives on two servers. Not any more.",
            "F I read the servers. Well, I looked at them for a long time.",
            "Y And?",
            "F Sal wants to flatten Maple Street. All of it. For a car park.",
            "Y Grandma's house is in Maple Street!",
            "F Who even visits him?"),
        // 25
        new Card("The Small Print",
            "Sal's lawyers carry his secrets around in briefcases. Nobody knows which ones. Take three and act like you have a meeting.",
            "F Three briefcases! One sandwich, one pair of socks, one secret.",
            "Y Read me the secret.",
            "F 'If anybody finds the deed to the castle, we are all fired.'",
            "Y What deed?"),
        // 26
        new Card("Top Floor",
            "Sal's company has three floors and two golden statues of Sal. Modest man. His letters are up there too. Remember: gold is loud when you drop it.",
            "F Two golden Sals. I put one in the bathroom. He's holding the towels.",
            "Y There was a letter from the bank on his desk. 'Box 1974 is still locked. Please stop calling us every day.'",
            "F Then let's go and unlock it. I've missed big round doors."),
        // 27
        new Card("Iron Mabel",
            "The first gang on the road to the castle. Mabel fixes bikes and breaks everything else. Ride off with one of hers, and take the petrol money.",
            "F Mabel wants to talk to you.",
            "Y Is she angry?",
            "F Very. Sal never paid her for nine bikes. She says the road is yours, and to say hello to him. With a hammer.",
            "Y One gang down."),
        // 28
        new Card("Lucky Lou",
            "The second gang. Lou never lost a game, because Sal gave Lou a crooked table. Fine. We take the table.",
            "Y There's a magnet under it. As big as a pizza.",
            "F Without the table Lou lost four games in a row. To Vinnie!",
            "Y Will Lou still guard the road?",
            "F Lou is too busy crying. Two gangs down. Also, Lou says the crocodiles in the castle are plastic."),
        // 29
        new Card("Big Tuna",
            "The last gang before Sal. Big Tuna has a harbour, a shark on the wall and a golden statue of himself. The fish come with us.",
            "S You took my shops. You took my gangs. You took my CHEESE!",
            "Y We're coming for her, Sal.",
            "S Three floors, little thief. Nobody ever got past the second.",
            "F Hello Sal, it's Fingers! Guess who built the locks on the third.",
            "S ...",
            "Y He hung up.",
            "F Put on your good shoes. We're going to the castle."),
        // 30
        new Card("Night Light",
            "Fingers can't sleep in the dark. Normal people buy a lamp. Fingers knows a power plant, and Sal's castle hangs on the same wire. Get the glowing rod. Do not lick it.",
            "F Look at it glow! Now I can read in bed!",
            "Y You read?",
            "F I look at the pictures. Oh, and I played with the wires a bit. From now on the cameras sleep for the first twenty seconds."),
        // 31
        new Card("Bad to the Bone",
            "Fingers insists that a dinosaur owes him twenty dollars. Sal gave the skull to the museum, so it's sort of business. Bring it, so they can talk it over.",
            "F Twenty dollars, Gerald. I haven't forgotten.",
            "Y What does he say?",
            "F He says Sal owes HIM forty.",
            "F But he's a good sport. He taught me the raptor walk. Heels up, tail out! Nobody will hear us now."),
        // 32
        new Card("The Lucky Hat",
            "The police have kept Fingers' lucky hat since 1987, together with a file about Sal. It's in the evidence room. Inside the police station. With the police.",
            "F My hat! It still smells like 1987!",
            "Y And the file about Sal?",
            "F Just an old photo. Young Sal in a diner, washing dishes. It says here he was the best they ever had.",
            "Y Good to know.",
            "F With this hat on, I can keep the cops busy for a bit longer.")
    };

    /// <summary>Shown when the story is over and the levels repeat.</summary>
    private static readonly Card encore = new Card("One More Job",
        "Grandma has her castle back and Sal does the dishes. But castles are expensive, and Vinnie has a new card game on Friday. You had better keep the van warm.");

    // Thoughts after a job that was done before.
    private static readonly string[] again =
    {
        "Same house, same sofa. They really should buy a dog.", "I know this place better than its owner by now.",
        "They bought everything new. How thoughtful of them.", "Practice makes perfect. Or it makes a pattern. Hm.",
        "Somewhere up there, Sal is counting. And getting a different number every night.", "My back hurts. Grandma would say: lift with your knees."
    };

    public static string TitleOf(int job)
    {
        return cards[job].Title;
    }

    public static string[] After(int job)
    {
        return cards[job].After;
    }

    public static string Again()
    {
        return "Y " + again[UnityEngine.Random.Range(0, again.Length)];
    }

    /// <summary>The comic that belongs to the first time a job is done, or null.</summary>
    public static string ComicAfter(int job)
    {
        switch (job)
        {
            case 2: return "fake";
            case 23: return "sal";
            case LevelCatalog.Prison: return "fingers";
            case LevelCatalog.Bank: return "deed";
            case LevelCatalog.Castle: return "ending";
            default: return null;
        }
    }

    /// <summary>The comic on the way to a job that was not done before, or null.</summary>
    public static string ComicBefore(int job)
    {
        return job == LevelCatalog.Castle && DataManager.Instance.CurrentGlobalData.JobWins[job] == 0 ? "castle" : null;
    }

    private static int lastShown = -1;

    /// <summary>Forgets what was shown, for a new game.</summary>
    public static void Reset()
    {
        lastShown = -1;
    }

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
