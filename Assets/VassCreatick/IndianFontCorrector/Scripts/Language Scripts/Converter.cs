using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace IndianFontCorrector
{
    public class Converter
    {
        protected List<CharacterAttributesTamil> mCharacterAttributesTamil = new List<CharacterAttributesTamil>();
        protected List<CharacterAttributesHindi> mCharacterAttributesHindi = new List<CharacterAttributesHindi>();
        protected List<CharacterAttributesTelugu> mCharacterAttributesTelugu = new List<CharacterAttributesTelugu>();
        protected List<CharacterAttributesKannada> mCharacterAttributesKannada = new List<CharacterAttributesKannada>();
        protected List<CharacterAttributesMalayalam> mCharacterAttributesMalayalam = new List<CharacterAttributesMalayalam>();
        protected List<CharacterAttributesBengali> mCharacterAttributesBengali = new List<CharacterAttributesBengali>();
        public Language Language { get; protected set; }
        public static Converter converter = new Converter();

        [Serializable]
        private class Wrapper<T>
        {
            public List<T> Items;
        }

        public virtual bool Init()
        {
            return true;
        }

        public virtual void Unload()
        {
            mCharacterAttributesHindi = null;
            mCharacterAttributesTamil = null;
            mCharacterAttributesTelugu = null;
            mCharacterAttributesKannada = null;
            mCharacterAttributesMalayalam = null;
            mCharacterAttributesBengali = null;
        }

        protected virtual bool LoadAttributesHindi(string fileName)
        {
            TextAsset textAsset = Resources.Load<TextAsset>(fileName);
            if (textAsset != null)
            {
                Wrapper<CharacterAttributesHindi> wrapper = JsonUtility.FromJson<Wrapper<CharacterAttributesHindi>>(textAsset.text);
                mCharacterAttributesHindi = wrapper?.Items;
                if (mCharacterAttributesHindi != null)
                {
                    return true;
                }
                else
                {
                    Debug.LogError("Failed to deserialize language data");
                    return false;
                }
            }
            else
            {
                Debug.LogError($"Failed to load {fileName}");
                return false;
            }
        }

        protected virtual bool LoadAttributesTamil(string fileName)
        {
            TextAsset textAsset = Resources.Load<TextAsset>(fileName);
            if (textAsset != null)
            {
                Wrapper<CharacterAttributesTamil> wrapper = JsonUtility.FromJson<Wrapper<CharacterAttributesTamil>>(textAsset.text);
                mCharacterAttributesTamil = wrapper?.Items;
                if (mCharacterAttributesTamil != null)
                {
                    return true;
                }
                else
                {
                    Debug.LogError("Failed to deserialize language data");
                    return false;
                }
            }
            else
            {
                Debug.LogError($"Failed to load {fileName}");
                return false;
            }
        }

        //load Telugu
        
        

        protected virtual bool LoadAttributesTelugu(string fileName)
        {
            TextAsset textAsset = Resources.Load<TextAsset>(fileName);
            if (textAsset != null)
            {
                string json = textAsset.text;
                if (json.TrimStart().StartsWith("["))
                {
                    json = "{ \"Items\": " + json + " }";
                    Debug.Log("Wrapped TeluguReplacement JSON array in object for Unity parsing.");
                }
                Wrapper<CharacterAttributesTelugu> wrapper = JsonUtility.FromJson<Wrapper<CharacterAttributesTelugu>>(json);
                mCharacterAttributesTelugu = wrapper?.Items;
                if (mCharacterAttributesTelugu != null)
                {
                    return true;
                }
                else
                {
                    Debug.LogError("Failed to deserialize language data");
                    return false;
                }
            }
            else
            {
                Debug.LogError($"Failed to load {fileName}");
                return false;
            }
        }

        protected virtual bool LoadAttributesKannada(string fileName)
        {
            TextAsset textAsset = Resources.Load<TextAsset>(fileName);
            if (textAsset != null)
            {
                Wrapper<CharacterAttributesKannada> wrapper = JsonUtility.FromJson<Wrapper<CharacterAttributesKannada>>(textAsset.text);
                mCharacterAttributesKannada = wrapper?.Items;
                if (mCharacterAttributesKannada != null)
                {
                    return true;
                }
                else
                {
                    Debug.LogError("Failed to deserialize language data");
                    return false;
                }
            }
            else
            {
                Debug.LogError($"Failed to load {fileName}");
                return false;
            }
        }

        protected virtual bool LoadAttributesMalayalam(string fileName)
        {
            TextAsset textAsset = Resources.Load<TextAsset>(fileName);
            if (textAsset != null)
            {
                Wrapper<CharacterAttributesMalayalam> wrapper = JsonUtility.FromJson<Wrapper<CharacterAttributesMalayalam>>(textAsset.text);
                mCharacterAttributesMalayalam = wrapper?.Items;
                if (mCharacterAttributesMalayalam != null)
                {
                    return true;
                }
                else
                {
                    Debug.LogError("Failed to deserialize language data");
                    return false;
                }
            }
            else
            {
                Debug.LogError($"Failed to load {fileName}");
                return false;
            }
        }

        protected virtual bool LoadAttributesBengali(string fileName)
        {
            TextAsset textAsset = Resources.Load<TextAsset>(fileName);
            if (textAsset != null)
            {
                Wrapper<CharacterAttributesBengali> wrapper = JsonUtility.FromJson<Wrapper<CharacterAttributesBengali>>(textAsset.text);
                mCharacterAttributesBengali = wrapper?.Items;
                if (mCharacterAttributesBengali != null)
                {
                    return true;
                }
                else
                {
                    Debug.LogError("Failed to deserialize language data");
                    return false;
                }
            }
            else
            {
                Debug.LogError($"Failed to load {fileName}");
                return false;
            }
        }

//convert language
        public virtual string Convert(string text)
        {
            Debug.LogError("Do not call base class. Derived class should handle all conversion.");
            return text;
        }
    }
}