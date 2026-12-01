using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

public class JsonDecodes : MonoBehaviour
{
    [Serializable]
    private class JsonItem
    {
        public string id;
        public string name;
        public float firstFloat;
        public float secondFloat;
    }

    [Serializable]
    private class JsonItemCollection
    {
        public JsonItem[] items;
    }

    [Serializable]
    private class JsonCode
    {
        public string id;
        public string name;
        public int code_number;
        public int code;
    }

    [Serializable]
    private class JsonCodeCollection
    {
        public JsonCode[] codes;
    }

    [Header("JSON files")]
    [Tooltip("JSON format: {\"items\":[{\"id\":\"safe_01\",\"name\":\"Safe\",\"firstFloat\":0,\"secondFloat\":10}]}")]
    [SerializeField] private TextAsset[] jsonFiles;
    [SerializeField] private bool decodeOnStart = true;

    [Header("Scene items")]
    [SerializeField] private bool findItemsAutomatically = true;
    [SerializeField] private MonoBehaviour[] itemObjects;

    [Header("Code inputs")]
    [SerializeField] private bool findCodeEnteringAutomatically = true;
    [SerializeField] private CodeEntering[] codeEnteringObjects;

    public int LoadedItems { get; private set; }
    public int FailedItems { get; private set; }

    private void Start()
    {
        if (decodeOnStart)
            DecodeJsonFiles();
    }

    [ContextMenu("Decode JSON files")]
    public void DecodeJsonFiles()
    {
        LoadedItems = 0;
        FailedItems = 0;

        Dictionary<string, IItem> sceneItems = CollectItems();
        if (sceneItems.Count == 0)
            Debug.LogWarning("JsonDecodes: no IItem objects were found in the scene.", this);

        if (jsonFiles == null || jsonFiles.Length == 0)
        {
            Debug.LogWarning("JsonDecodes: no JSON files are assigned.", this);
            return;
        }

        foreach (TextAsset jsonFile in jsonFiles)
            DecodeFile(jsonFile, sceneItems);

        Debug.Log($"JsonDecodes: loaded {LoadedItems} item(s), failed {FailedItems} item(s).", this);
    }

    private void DecodeFile(TextAsset jsonFile, Dictionary<string, IItem> sceneItems)
    {
        if (jsonFile == null || string.IsNullOrWhiteSpace(jsonFile.text))
        {
            FailedItems++;
            Debug.LogWarning("JsonDecodes: an assigned JSON file is empty.", this);
            return;
        }

        if (DecodeSeparateCodeObjects(jsonFile.text, jsonFile.name))
            return;

        JsonItemCollection collection;
        try
        {
            collection = JsonUtility.FromJson<JsonItemCollection>(jsonFile.text);
        }
        catch (Exception exception)
        {
            FailedItems++;
            Debug.LogError($"JsonDecodes: failed to parse '{jsonFile.name}': {exception.Message}", this);
            return;
        }

        JsonCodeCollection codeCollection = JsonUtility.FromJson<JsonCodeCollection>(jsonFile.text);
        if (codeCollection != null && codeCollection.codes != null)
        {
            foreach (JsonCode codeData in codeCollection.codes)
                ApplyCodeData(codeData, jsonFile.name);
            return;
        }

        if (collection != null && collection.items != null)
        {
            foreach (JsonItem data in collection.items)
                ApplyData(data, jsonFile.name, sceneItems);
            return;
        }

        JsonItem singleItem = JsonUtility.FromJson<JsonItem>(jsonFile.text);
        if (singleItem == null)
        {
            FailedItems++;
            Debug.LogError($"JsonDecodes: '{jsonFile.name}' must contain an item object or an 'items' array.", this);
            return;
        }

        if (TryReadInt(jsonFile.text, "code_number", out int codeNumber))
        {
            if (!TryReadInt(jsonFile.text, "code", out int codeValue))
            {
                FailedItems++;
                Debug.LogError($"JsonDecodes: code value is missing in '{jsonFile.name}'.", this);
                return;
            }

            ApplyCodeData(new JsonCode
            {
                id = singleItem.id,
                name = singleItem.name,
                code_number = codeNumber,
                code = codeValue
            }, jsonFile.name);
            return;
        }

        if (TryReadFloat(jsonFile.text, "max fuel", out float maxFuel) &&
            TryReadFloat(jsonFile.text, "\u043f\u043e\u0442\u0440\u0435\u0431\u043b\u0435\u043d\u0438\u0435", out float fuelUse))
        {
            ApplyLightningData(singleItem, maxFuel, fuelUse, jsonFile.name, sceneItems);
            return;
        }

        // Support for a single Enemy JSON object with localized/custom field names.
        if (!TryReadFloat(jsonFile.text, "Скорость врага", out singleItem.firstFloat) &&
            !TryReadFloat(jsonFile.text, "firstFloat", out singleItem.firstFloat))
            singleItem.firstFloat = -1f;

        if (!TryReadFloat(jsonFile.text, "Attack Treshold", out singleItem.secondFloat) &&
            !TryReadFloat(jsonFile.text, "secondFloat", out singleItem.secondFloat))
            singleItem.secondFloat = -1f;

        if (TryReadFloat(jsonFile.text, "\u0421\u043a\u043e\u0440\u043e\u0441\u0442\u044c \u0432\u0440\u0430\u0433\u0430", out float localizedEnemySpeed))
            singleItem.firstFloat = localizedEnemySpeed;

        ApplyData(singleItem, jsonFile.name, sceneItems);
    }

    private void ApplyLightningData(
        JsonItem data,
        float maxFuel,
        float fuelUse,
        string fileName,
        Dictionary<string, IItem> sceneItems)
    {
        if (data == null || string.IsNullOrWhiteSpace(data.id) || string.IsNullOrWhiteSpace(data.name))
        {
            FailedItems++;
            Debug.LogError($"JsonDecodes: lighting id and name cannot be empty in '{fileName}'.", this);
            return;
        }

        if (maxFuel < 0f || float.IsNaN(maxFuel) || float.IsInfinity(maxFuel))
        {
            FailedItems++;
            Debug.LogError($"JsonDecodes: max fuel must be a finite value >= 0 in '{fileName}'.", this);
            return;
        }

        if (float.IsNaN(fuelUse) || float.IsInfinity(fuelUse))
        {
            FailedItems++;
            Debug.LogError($"JsonDecodes: fuel consumption must be a finite value in '{fileName}'.", this);
            return;
        }

        if (!sceneItems.TryGetValue(data.id, out IItem item))
        {
            FailedItems++;
            Debug.LogWarning($"JsonDecodes: no scene object with IItem.id '{data.id}'.", this);
            return;
        }

        item.name = data.name;
        item.firstFloat = maxFuel;
        item.secondFloat = fuelUse;
        LoadedItems++;
    }

    private bool DecodeSeparateCodeObjects(string json, string fileName)
    {
        MatchCollection matches = Regex.Matches(
            json,
            "\\{[^{}]*\\\"code_number\\\"\\s*:\\s*-?\\d+[^{}]*\\}",
            RegexOptions.Singleline);

        if (matches.Count == 0)
            return false;

        foreach (Match match in matches)
        {
            JsonCode codeData = JsonUtility.FromJson<JsonCode>(match.Value);
            if (codeData == null ||
                !TryReadInt(match.Value, "code_number", out codeData.code_number) ||
                !TryReadInt(match.Value, "code", out codeData.code))
            {
                FailedItems++;
                Debug.LogError($"JsonDecodes: invalid code object in '{fileName}'.", this);
                continue;
            }

            ApplyCodeData(codeData, fileName);
        }

        return true;
    }

    private void ApplyData(JsonItem data, string fileName, Dictionary<string, IItem> sceneItems)
    {
        if (!ValidateData(data, fileName))
        {
            FailedItems++;
            return;
        }

        if (!sceneItems.TryGetValue(data.id, out IItem item))
        {
            FailedItems++;
            Debug.LogWarning($"JsonDecodes: no scene object with IItem.id '{data.id}'.", this);
            return;
        }

        item.name = data.name;
        item.firstFloat = data.firstFloat;
        item.secondFloat = data.secondFloat;
        LoadedItems++;
    }

    private bool TryReadFloat(string json, string propertyName, out float value)
    {
        string pattern = $"\\\"{Regex.Escape(propertyName)}\\\"\\s*:\\s*(-?(?:\\d+(?:\\.\\d*)?|\\.\\d+)(?:[eE][+-]?\\d+)?)";
        Match match = Regex.Match(json, pattern);
        value = 0;
        return match.Success && float.TryParse(
            match.Groups[1].Value,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out value);
    }

    private bool TryReadInt(string json, string propertyName, out int value)
    {
        string pattern = $"\\\"{Regex.Escape(propertyName)}\\\"\\s*:\\s*(-?\\d+)";
        Match match = Regex.Match(json, pattern);
        value = 0;
        return match.Success && int.TryParse(
            match.Groups[1].Value,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out value);
    }

    private void ApplyCodeData(JsonCode data, string fileName)
    {
        if (data == null || string.IsNullOrWhiteSpace(data.id) || string.IsNullOrWhiteSpace(data.name))
        {
            FailedItems++;
            Debug.LogError($"JsonDecodes: code id and name cannot be empty in '{fileName}'.", this);
            return;
        }

        if (data.code_number <= 0 || data.code < 0)
        {
            FailedItems++;
            Debug.LogError($"JsonDecodes: code_number must be > 0 and code must be >= 0 for '{data.id}'.", this);
            return;
        }

        CodeEntering[] targets = GetCodeEnteringObjects();
        if (targets.Length == 0)
        {
            FailedItems++;
            Debug.LogWarning("JsonDecodes: no CodeEntering objects were found in the scene.", this);
            return;
        }

        int index = data.code_number - 1;
        bool applied = false;
        foreach (CodeEntering target in targets)
        {
            target.SetCorrectCode(index, data.code);
            applied = true;
        }

        if (applied)
            LoadedItems++;
        else
            FailedItems++;
    }

    private CodeEntering[] GetCodeEnteringObjects()
    {
        if (codeEnteringObjects != null && codeEnteringObjects.Length > 0)
            return codeEnteringObjects;

        if (findCodeEnteringAutomatically)
            return FindObjectsOfType<CodeEntering>(true);

        return Array.Empty<CodeEntering>();
    }

    private bool ValidateData(JsonItem data, string fileName)
    {
        if (data == null)
        {
            Debug.LogError($"JsonDecodes: null item in '{fileName}'.", this);
            return false;
        }

        if (string.IsNullOrWhiteSpace(data.id))
        {
            Debug.LogError($"JsonDecodes: item id cannot be empty in '{fileName}'.", this);
            return false;
        }

        if (string.IsNullOrWhiteSpace(data.name))
        {
            Debug.LogError($"JsonDecodes: name is empty for item '{data.id}'.", this);
            return false;
        }

        if (float.IsNaN(data.firstFloat) || float.IsInfinity(data.firstFloat) || data.firstFloat < 0f)
        {
            Debug.LogError($"JsonDecodes: firstFloat must be a finite value >= 0 for item '{data.id}'.", this);
            return false;
        }

        if (float.IsNaN(data.secondFloat) || float.IsInfinity(data.secondFloat) || data.secondFloat < 0f)
        {
            Debug.LogError($"JsonDecodes: secondFloat must be a finite value >= 0 for item '{data.id}'.", this);
            return false;
        }

        return true;
    }

    private Dictionary<string, IItem> CollectItems()
    {
        Dictionary<string, IItem> result = new Dictionary<string, IItem>();

        if (findItemsAutomatically)
        {
            MonoBehaviour[] behaviours = FindObjectsOfType<MonoBehaviour>(true);
            foreach (MonoBehaviour behaviour in behaviours)
                TryAddItem(behaviour, result);
        }

        if (itemObjects != null)
        {
            foreach (MonoBehaviour behaviour in itemObjects)
                TryAddItem(behaviour, result);
        }

        return result;
    }

    private void TryAddItem(MonoBehaviour behaviour, Dictionary<string, IItem> items)
    {
        if (behaviour == null || !(behaviour is IItem item))
            return;

        if (string.IsNullOrWhiteSpace(item.id))
        {
            Debug.LogWarning($"JsonDecodes: object '{behaviour.name}' has an empty IItem.id.", behaviour);
            return;
        }

        if (items.ContainsKey(item.id))
        {
            Debug.LogError($"JsonDecodes: duplicate IItem.id '{item.id}' in the scene.", behaviour);
            return;
        }

        items.Add(item.id, item);
    }
}
