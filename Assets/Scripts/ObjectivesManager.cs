using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ObjectivesManager : MonoBehaviour
{
    [Serializable]
    public class ObjCountAndIndexesClass
    {
        [SerializeField] private string name;
        public bool NotCountableInVan;
        public int ObjCount;
        public int[] AllObjIndexes;
    }

    [Serializable]
    public class ObjectiveClass
    {
        [SerializeField] private string name;
        public string[] AllObjTextInOrder;
        public ObjCountAndIndexesClass[] ObjCountAndIndexes;
    }

    public static ObjectivesManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI objectiveText;
    [SerializeField] private ObjectiveClass[] allObjectives;

    private ObjectiveClass currentObjective;
    private string objectiveFinalString;
    private int countAllItemsLeft;
    private Image shade;
    private int levelIndex;
    private string opening = ConstantStrings.StealString;

    // Room in the text for a picture of what is wanted. The letters are not seen.
    private const string pictureRoom = "<nobr><link=\"{0}\"><alpha=#00>MM<alpha=#FF></link> ";
    private const float pictureSize = 32f;
    private readonly List<Image> pictures = new List<Image>();
    private int[] pictureItems = new int[0];

    private void Awake()
    {
        Instance = this;
    }

    //private void Start()
    //{
    //    levelIndex = DataManager.Instance.ReturnCurrentLevelIndex();
    //    currentObjective = allObjectives[levelIndex];
    //}

    public void InitObjectiveManager(int lvlIndex)
    {
        levelIndex = lvlIndex;
        AddShade();

        if (Building.Current != null)
        {
            UseGoals(Building.Current.Goals);

            if (Building.Current.Opening != null)
                opening = ConstantStrings.ObjectiveIconString + Building.Current.Opening + " ";
        }
        else if (LevelCatalog.IsComposed(levelIndex))
        {
            UseGoals(LevelCatalog.Get(levelIndex).Goals);
        }
        else
        {
            currentObjective = allObjectives[levelIndex];
        }
    }

    // A dark strip behind the text, so it can be read in front of light walls.
    private void AddShade()
    {
        shade = new GameObject("ObjectiveShade", typeof(RectTransform)).AddComponent<Image>();
        shade.color = new Color(0f, 0f, 0f, 0.45f);
        shade.raycastTarget = false;

        RectTransform text = objectiveText.rectTransform;
        RectTransform rect = shade.rectTransform;
        rect.SetParent(text.parent, false);
        rect.SetSiblingIndex(text.GetSiblingIndex());
        rect.anchorMin = text.anchorMin;
        rect.anchorMax = text.anchorMax;
        rect.pivot = text.pivot;
        rect.anchoredPosition = text.anchoredPosition;
    }

    private void Update()
    {
        // The text appears and leaves with the rest of the game screen, and changes with every goal.
        shade.enabled = objectiveText.isActiveAndEnabled;
        Vector2 room = objectiveText.rectTransform.sizeDelta;
        Vector2 size = objectiveText.GetPreferredValues(objectiveText.text, room.x, 200f);
        shade.rectTransform.sizeDelta = new Vector2(Mathf.Min(size.x, room.x) + 24f, size.y + 10f);
        PlacePictures();
    }

    private void UseGoals(LevelCatalog.Goal[] goals)
    {
        currentObjective = FromGoals(goals);
        pictureItems = Array.ConvertAll(goals, goal => goal.Items[0]);

        foreach (int item in pictureItems)
        {
            // A white frame like the one around the pictures of the first levels.
            Image frame = AddImage("GoalPicture", objectiveText.transform, pictureSize);
            frame.gameObject.SetActive(false);

            Image picture = AddImage("Picture", frame.transform, pictureSize - 3f);
            picture.sprite = PictureOf(item);
            picture.preserveAspect = true;
            pictures.Add(picture);
        }

        for (int i = 0; i < goals.Length; ++i)
        {
            if (pictures[i].sprite != null)
                currentObjective.AllObjTextInOrder[i] = string.Format(pictureRoom, i) + goals[i].Text;
        }
    }

    private static Image AddImage(string name, Transform parent, float size)
    {
        Image image = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
        image.raycastTarget = false;
        image.rectTransform.SetParent(parent, false);
        image.rectTransform.sizeDelta = Vector2.one * size;
        return image;
    }

    private static Sprite PictureOf(int item)
    {
        if (item == LootCatalog.Prisoner)
            return Resources.Load<Sprite>("Faces/fingers");

        return item >= 0 ? ItemsDatabaseManager.Instance.ReturnItemSpr(item) : null;
    }

    // The pictures sit where the text left room for them, and go when their goal is done.
    private void PlacePictures()
    {
        if (pictures.Count == 0)
            return;

        TMP_TextInfo info = objectiveText.textInfo;

        foreach (Image picture in pictures)
            picture.transform.parent.gameObject.SetActive(false);

        for (int i = 0; i < info.linkCount; ++i)
        {
            TMP_LinkInfo link = info.linkInfo[i];
            int number;

            if (link.linkTextLength == 0 || !int.TryParse(link.GetLinkID(), out number) || number >= pictures.Count)
                continue;

            TMP_CharacterInfo first = info.characterInfo[link.linkTextfirstCharacterIndex];
            TMP_CharacterInfo last = info.characterInfo[link.linkTextfirstCharacterIndex + link.linkTextLength - 1];

            Transform frame = pictures[number].transform.parent;
            frame.gameObject.SetActive(objectiveText.text.Contains("<link"));
            frame.localPosition = (first.bottomLeft + last.topRight) / 2f;
        }
    }

    private static ObjectiveClass FromGoals(LevelCatalog.Goal[] goals)
    {
        ObjectiveClass objective = new ObjectiveClass
        {
            AllObjTextInOrder = new string[goals.Length],
            ObjCountAndIndexes = new ObjCountAndIndexesClass[goals.Length]
        };

        for (int i = 0; i < goals.Length; ++i)
        {
            LevelCatalog.Goal goal = goals[i];

            objective.AllObjTextInOrder[i] = goal.Text;
            objective.ObjCountAndIndexes[i] = new ObjCountAndIndexesClass
            {
                NotCountableInVan = goal.Pocket,
                ObjCount = goal.Count,
                AllObjIndexes = goal.Items
            };
        }

        return objective;
    }

    /// <summary>What the job still asks for.</summary>
    public ObjCountAndIndexesClass[] Goals { get { return currentObjective.ObjCountAndIndexes; } }

    /// <summary>How many things the van has to take for the job.</summary>
    public int ItemsForVan
    {
        get
        {
            int count = 0;

            foreach (ObjCountAndIndexesClass wanted in currentObjective.ObjCountAndIndexes)
                count += wanted.NotCountableInVan ? 0 : wanted.ObjCount;

            return count;
        }
    }

    /// <summary>Is this item still missing for the job?</summary>
    public bool IsWanted(int itemIndex)
    {
        foreach (ObjCountAndIndexesClass wanted in currentObjective.ObjCountAndIndexes)
        {
            if (wanted.ObjCount > 0 && Array.IndexOf(wanted.AllObjIndexes, itemIndex) >= 0)
                return true;
        }

        return false;
    }

    public bool UpdateObjective(int itemIndex)
    {
        objectiveFinalString = string.Empty;
        objectiveFinalString += opening;

        if(itemIndex != -2)
        {
            for (int i = 0; i < currentObjective.ObjCountAndIndexes.Length; ++i)
            {
                for(int j = 0; j < currentObjective.ObjCountAndIndexes[i].AllObjIndexes.Length; ++j)
                {
                    //Condition for stealing any item
                    if(currentObjective.ObjCountAndIndexes[i].AllObjIndexes[j] == -1)
                    {
                        if(currentObjective.ObjCountAndIndexes[i].ObjCount > 0)
                            --currentObjective.ObjCountAndIndexes[i].ObjCount;

                        break;
                    }

                    //Condition for stealing specific item
                    if (itemIndex == currentObjective.ObjCountAndIndexes[i].AllObjIndexes[j])
                    {
                        if (currentObjective.ObjCountAndIndexes[i].ObjCount > 0)
                            --currentObjective.ObjCountAndIndexes[i].ObjCount;
                    }
                }
            }
        }

        int countObjZeros = 0;

        for (int i = 0; i < currentObjective.AllObjTextInOrder.Length; ++i)
        {
            
            if (i < currentObjective.ObjCountAndIndexes.Length)
            {
                if (currentObjective.ObjCountAndIndexes[i].ObjCount == 0)
                {
                    ++countObjZeros;

                    if (countObjZeros == currentObjective.ObjCountAndIndexes.Length)
                    {
                        objectiveFinalString = ConstantStrings.ObjectiveCompleteString;
                        objectiveText.text = objectiveFinalString;
                        return true;
                    }
                    else
                    {
                        continue;
                    }
                }
            }

            if(i > 0)
            {
                if(i < currentObjective.AllObjTextInOrder.Length - 1)
                {
                    if(currentObjective.ObjCountAndIndexes[i - 1].ObjCount != 0)
                        objectiveFinalString += ConstantStrings.CommaStringWithSpaces;
                }
                else
                {
                    if (currentObjective.ObjCountAndIndexes[i - 1].ObjCount != 0)
                        objectiveFinalString += ConstantStrings.AndStringWithSpaces;
                }
            }

            objectiveFinalString += currentObjective.AllObjTextInOrder[i] + " ";

            if (i < currentObjective.ObjCountAndIndexes.Length)
            {
                objectiveFinalString += "x" + currentObjective.ObjCountAndIndexes[i].ObjCount.ToString() + (i < pictures.Count ? "</nobr>" : "");
            }
        }

        objectiveText.text = objectiveFinalString;

        return false;
    }

    public bool NoMoreSpaceForReqieredItems(int count) // max van capacity - count
    {
        countAllItemsLeft = 0;

        for (int i = 0; i < currentObjective.ObjCountAndIndexes.Length; ++i)
        {
            if(!currentObjective.ObjCountAndIndexes[i].NotCountableInVan)
                countAllItemsLeft += currentObjective.ObjCountAndIndexes[i].ObjCount;
        }

        if (countAllItemsLeft <= count)
            return false;

        return true;
    }
}
