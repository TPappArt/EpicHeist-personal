using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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
    private int levelIndex;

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
        currentObjective = LevelCatalog.IsComposed(levelIndex)
            ? FromCatalog(LevelCatalog.Get(levelIndex))
            : allObjectives[levelIndex];
    }

    private static ObjectiveClass FromCatalog(LevelCatalog.Definition definition)
    {
        ObjectiveClass objective = new ObjectiveClass
        {
            AllObjTextInOrder = new string[definition.Goals.Length],
            ObjCountAndIndexes = new ObjCountAndIndexesClass[definition.Goals.Length]
        };

        for (int i = 0; i < definition.Goals.Length; ++i)
        {
            LevelCatalog.Goal goal = definition.Goals[i];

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

    public bool UpdateObjective(int itemIndex)
    {
        objectiveFinalString = string.Empty;
        objectiveFinalString += ConstantStrings.StealString;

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
                objectiveFinalString += "x" + currentObjective.ObjCountAndIndexes[i].ObjCount.ToString();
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
