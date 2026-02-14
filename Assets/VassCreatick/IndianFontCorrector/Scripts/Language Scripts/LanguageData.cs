using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


    // Start is called before the first frame update
    [Serializable]
    public class CharacterAttributesTamil
    {
        [SerializeField] private string character;
        [SerializeField] private List<string> characterCombinations;
        [SerializeField] private string characterHexValue;
        [SerializeField] private string charName;

        public string Character => character;
        public List<string> CharacterCombinations => characterCombinations;
        public string CharacterHexValue => characterHexValue;
        public string CharName => charName;
    }

[Serializable]
public class CharacterAttributesHindi
    {
        [SerializeField] private string character;

        [SerializeField] private bool append;
        [SerializeField] private bool appendBefore;
        [SerializeField] private bool appendFirst;
        [SerializeField] private bool appendStart;
        [SerializeField] private List<string> characterCombinations;
        [SerializeField] private string characterHexValue;
        [SerializeField] private string characterHexValue2;
        [SerializeField] private string charRetain;
        [SerializeField] private string charRetain2;
        [SerializeField] private string charName;

        public string Character => character;
        public bool Append => append;
        public bool AppendBefore => appendBefore;
        public bool AppendFirst => appendFirst;
        public bool AppendStart => appendStart;
        public List<string> CharacterCombinations => characterCombinations;
        public string CharacterHexValue => characterHexValue;
        public string CharacterHexValue2 => characterHexValue2;
        public string CharRetain => charRetain;
        public string CharRetain2 => charRetain2;
        public string CharName => charName;
    }
[Serializable]
public class CharacterAttributesTelugu
{
    [SerializeField] private string character;
    [SerializeField] private bool append;
    [SerializeField] private bool append2;
    [SerializeField] private bool append3;
    [SerializeField] private bool append4;
    [SerializeField] private bool append5;
    [SerializeField] private List<string> characterCombinations;
    [SerializeField] private string characterHexValue;
    [SerializeField] private string characterHexValue2;
    [SerializeField] private string characterHexValue3;
    [SerializeField] private string characterHexValue4;
    [SerializeField] private string characterHexValue5;
    [SerializeField] private string charName;

    public string Character => character;
    public bool Append => append;
    public bool Append2 => append2;
    public bool Append3 => append3;
    public bool Append4 => append4;
    public bool Append5 => append5;
    public List<string> CharacterCombinations => characterCombinations;
    public string CharacterHexValue => characterHexValue;
    public string CharacterHexValue2 => characterHexValue2;
    public string CharacterHexValue3 => characterHexValue3;
    public string CharacterHexValue4 => characterHexValue4;
    public string CharacterHexValue5 => characterHexValue5;
    public string CharName => charName;
}

[Serializable]
public class CharacterAttributesKannada
{
    [SerializeField] private string character;
    [SerializeField] private bool append;
    [SerializeField] private bool append2;
    [SerializeField] private bool append3;
    [SerializeField] private bool append4;
    [SerializeField] private bool append5;
    [SerializeField] private List<string> characterCombinations;
    [SerializeField] private string characterHexValue;
    [SerializeField] private string characterHexValue2;
    [SerializeField] private string characterHexValue3;
    [SerializeField] private string characterHexValue4;
    [SerializeField] private string characterHexValue5;
    [SerializeField] private string charName;

    public string Character => character;
    public bool Append => append;
    public bool Append2 => append2;
    public bool Append3 => append3;
    public bool Append4 => append4;
    public bool Append5 => append5;
    public List<string> CharacterCombinations => characterCombinations;
    public string CharacterHexValue => characterHexValue;
    public string CharacterHexValue2 => characterHexValue2;
    public string CharacterHexValue3 => characterHexValue3;
    public string CharacterHexValue4 => characterHexValue4;
    public string CharacterHexValue5 => characterHexValue5;
    public string CharName => charName;
}

[Serializable]
public class CharacterAttributesMalayalam
{
    [SerializeField] private string character;
    [SerializeField] private bool change;
    [SerializeField] private bool change2;
    [SerializeField] private bool change3;
    [SerializeField] private bool change4;
    [SerializeField] private bool append;
    [SerializeField] private bool append2;
    [SerializeField] private bool append3;
    [SerializeField] private bool append4;
    [SerializeField] private List<string> characterCombinations;
    [SerializeField] private string characterHexValue;
    [SerializeField] private string characterHexValue2;
    [SerializeField] private string characterHexValue3;
    [SerializeField] private string characterHexValue4;
    [SerializeField] private string charName;

    public string Character => character;
    public bool Change => change;
    public bool Change2 => change2;
    public bool Change3 => change3;
    public bool Change4 => change4;
    public bool Append => append;
    public bool Append2 => append2;
    public bool Append3 => append3;
    public bool Append4 => append4;
    public List<string> CharacterCombinations => characterCombinations;
    public string CharacterHexValue => characterHexValue;
    public string CharacterHexValue2 => characterHexValue2;
    public string CharacterHexValue3 => characterHexValue3;
    public string CharacterHexValue4 => characterHexValue4;
    public string CharName => charName;
}

[Serializable]
public class CharacterAttributesBengali
{
    [SerializeField] private string character;
    [SerializeField] private bool append;
    [SerializeField] private bool append2;
    [SerializeField] private List<string> characterCombinations;
    [SerializeField] private string characterHexValue;
    [SerializeField] private string characterHexValue2;
    [SerializeField] private string characterHexValue3;
    [SerializeField] private string charName;

    public string Character => character;
    public bool Append => append;
    public bool Append2 => append2;
    public List<string> CharacterCombinations => characterCombinations;
    public string CharacterHexValue => characterHexValue;
    public string CharacterHexValue2 => characterHexValue2;
    public string CharacterHexValue3 => characterHexValue3;
    public string CharName => charName;
}

public enum Language
{
    None=-1,
    English,
    Tamil,
    Hindi,
    Telugu,
    Kannada,
    Malayalam,
    Bengali,
    Gujrathi,
    Marathi
  
}

