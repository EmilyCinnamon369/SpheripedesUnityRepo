using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TemplateBuilderUI : MonoBehaviour {
    [Header("Data")]
    [SerializeField] private PartDatabase partDatabase;
    [SerializeField] private SpheripedeTemplate templatePrefab; // see below

    [Header("UI — Dropdowns")]
    [SerializeField] private TMP_Dropdown headDropdown;
    [SerializeField] private TMP_Dropdown bodyDropdown;
    [SerializeField] private TMP_Dropdown legsDropdown;
    [SerializeField] private TMP_Dropdown eyesDropdown;
    [SerializeField] private TMP_Dropdown rearDropdown;
    [SerializeField] private TMP_Dropdown antennaeDropdown;
    [SerializeField] private TMP_Dropdown mouthDropdown;
    [SerializeField] private TMP_Dropdown specialDropdown;

    [Header("UI — Other")]
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TextMeshProUGUI previewText;
    [SerializeField] private Button saveButton;
    [SerializeField] private TextMeshProUGUI teamListText;
    [SerializeField] private Button clearTeamButton;
    [SerializeField] private Button confirmButton;
    public const int MAX_TEAM_SIZE = 6;

    // Per-slot state: which PartData is selected for each slot
    private List<PartData> _headOptions = new();
    private List<PartData> _bodyOptions = new();
    private List<PartData> _legsOptions = new();
    private List<PartData> _rearOptions = new();
    private List<PartData> _eyesOptions = new();
    private List<PartData> _mouthOptions = new();
    private List<PartData> _antennaeOptions = new();
    private List<PartData> _specialOptions = new();

    // Saved templates (the player's "team")
    private List<SpheripedeTemplate> _savedTemplates = new();
    public event System.Action<List<string>> OnTeamConfirmed;

    private void Start() {
        RefreshSaveButtonState();
        PopulateDropdowns();
        saveButton.onClick.AddListener(OnSaveClicked);
        RefreshPreview();
        clearTeamButton.onClick.AddListener(OnClearTeamClicked);
        confirmButton.gameObject.SetActive(false);
        confirmButton.onClick.AddListener(OnConfirmClicked);
    }

    // --- Dropdown setup ---

    private void PopulateDropdowns() {
        _headOptions = partDatabase.GetPartsByCategory(PartCategory.Head);
        _bodyOptions = partDatabase.GetPartsByCategory(PartCategory.Body);
        _legsOptions = partDatabase.GetPartsByCategory(PartCategory.Legs);
        _eyesOptions = partDatabase.GetPartsByCategory(PartCategory.Eyes);
        _antennaeOptions = partDatabase.GetPartsByCategory(PartCategory.Antennae);
        _rearOptions = partDatabase.GetPartsByCategory(PartCategory.Rear);
        _mouthOptions = partDatabase.GetPartsByCategory(PartCategory.Mouth);
        _specialOptions = partDatabase.GetPartsByCategory(PartCategory.Special);

        PopulateDropdown(headDropdown, _headOptions, "Head");
        PopulateDropdown(bodyDropdown, _bodyOptions, "Body");
        PopulateDropdown(legsDropdown, _legsOptions, "Legs");
        PopulateDropdown(rearDropdown, _rearOptions, "Rear");
        PopulateDropdown(eyesDropdown, _eyesOptions, "Eyes");
        PopulateDropdown(antennaeDropdown, _antennaeOptions, "Antennae");
        PopulateDropdown(mouthDropdown, _mouthOptions, "Mouth");
        PopulateDropdown(specialDropdown, _specialOptions, "Special");

        headDropdown.onValueChanged.AddListener(_ => RefreshPreview());
        bodyDropdown.onValueChanged.AddListener(_ => RefreshPreview());
        legsDropdown.onValueChanged.AddListener(_ => RefreshPreview());
        rearDropdown.onValueChanged.AddListener(_ => RefreshPreview());
        eyesDropdown.onValueChanged.AddListener(_ => RefreshPreview());
        mouthDropdown.onValueChanged.AddListener(_ => RefreshPreview());
        antennaeDropdown.onValueChanged.AddListener(_ => RefreshPreview());
        specialDropdown.onValueChanged.AddListener(_ => RefreshPreview());
    }

    private void PopulateDropdown(TMP_Dropdown dropdown, List<PartData> options, string label) {
        dropdown.ClearOptions();
        var optionLabels = new List<string>();
        foreach (var part in options) {
            optionLabels.Add(part != null ? part.partName : $"(no {label})");
        }
        // Add an "empty" option at the top for optional slots
        optionLabels.Insert(0, $"No {label}");
        options.Insert(0, null);

        dropdown.AddOptions(optionLabels);
        dropdown.value = 0;
    }

    // --- Preview ---

    private void RefreshPreview() {
        RefreshSaveButtonState();
        var preview = new SpheripedeTemplate {
            head = GetSelected(headDropdown, _headOptions),
            body = GetSelected(bodyDropdown, _bodyOptions),
            legs = GetSelected(legsDropdown, _legsOptions),
            eyes = GetSelected(eyesDropdown, _eyesOptions),
            antennae = GetSelected(antennaeDropdown, _antennaeOptions),
            rear = GetSelected(rearDropdown, _rearOptions),
            mouth = GetSelected(mouthDropdown, _mouthOptions),
            special = GetSelected(specialDropdown, _specialOptions),
        };

        var stats = preview.GetStats();
        previewText.text =
            $"Stats:\n"+
            $"Max HP: {stats.maxHP:0.#}\n" +
            $"Attack: {stats.attack:0.#}\n" +
            $"Defense: {stats.defense:0.#}\n" +
            $"Speed: {stats.speed:0.#}\n";
    }

    private PartData GetSelected(TMP_Dropdown dropdown, List<PartData> options) {
        if (dropdown.value < 0 || dropdown.value >= options.Count) return null;
        return options[dropdown.value];
    }

    // --- Save ---

    private void OnSaveClicked() {
        if (_savedTemplates.Count >= MAX_TEAM_SIZE) {
            Debug.LogWarning($"Team is full ({MAX_TEAM_SIZE}/{MAX_TEAM_SIZE}). Cannot add more.");
            return;
        }
        string name = string.IsNullOrEmpty(nameInput.text) ? "Untitled" : nameInput.text;

        var template = ScriptableObject.CreateInstance<SpheripedeTemplate>();
        template.templateName = name;
        // No GUID — we'll send part IDs instead
        template.head = GetSelected(headDropdown, _headOptions);
        template.body = GetSelected(bodyDropdown, _bodyOptions);
        template.legs = GetSelected(legsDropdown, _legsOptions);
        template.eyes = GetSelected(eyesDropdown, _eyesOptions);
        template.antennae = GetSelected(antennaeDropdown, _antennaeOptions);
        template.rear = GetSelected(rearDropdown, _rearOptions);
        template.mouth = GetSelected(mouthDropdown, _mouthOptions);
        template.special = GetSelected(specialDropdown, _specialOptions);

        _savedTemplates.Add(template);
        RefreshTeamList();
        Debug.Log($"Saved template '{name}'.");
    }

    private void RefreshTeamList() {
        RefreshSaveButtonState();
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("Your team:");
        foreach (var t in _savedTemplates) {
            sb.AppendLine($"- {t.templateName}");
        }
        teamListText.text = sb.ToString();
    }

    private void RefreshSaveButtonState() {
        saveButton.interactable = _savedTemplates.Count < MAX_TEAM_SIZE;
        bool atCap = _savedTemplates.Count >= MAX_TEAM_SIZE;
        saveButton.interactable = !atCap;
        confirmButton.gameObject.SetActive(atCap);
    }

    private void OnClearTeamClicked() {
        _savedTemplates.Clear();
        RefreshTeamList();
        RefreshSaveButtonState();
    }

    // --- Public access for Ready button ---

    public List<string> GetSavedTemplateIds() {
        var ids = new List<string>();
        foreach (var t in _savedTemplates) {
            ids.Add(string.Join("|",
                PartIdOrEmpty(t.head),
                PartIdOrEmpty(t.body),
                PartIdOrEmpty(t.legs),
                PartIdOrEmpty(t.eyes),
                PartIdOrEmpty(t.antennae),
                PartIdOrEmpty(t.rear),
                PartIdOrEmpty(t.mouth),
                PartIdOrEmpty(t.special)));
        }
        return ids;
    }

    private string PartIdOrEmpty(PartData p) {
        if (p == null) return "";
        return p.partId ?? "";
    }

    // on confirmation of full player team
    //private void OnConfirmClicked() {
    //    if (_savedTemplates.Count < MAX_TEAM_SIZE) {
    //        Debug.LogWarning("Confirm clicked before team is full — ignoring.");
    //        return;
    //    }
//
//        var ids = new List<string>();
    //    foreach (var t in _savedTemplates) {
    //        ids.Add(t.templateId);
    //    }
//
    //    Debug.Log($"Team confirmed with {ids.Count} templates.");
    //    OnTeamConfirmed?.Invoke(ids);
    //}

    private void OnConfirmClicked() {
        if (_savedTemplates.Count < MAX_TEAM_SIZE) {
            Debug.LogWarning("Confirm clicked before team is full — ignoring.");
            return;
        }

        var ids = GetSavedTemplateIds();  // ← use the helper, not the inline loop
        Debug.Log($"Team confirmed with {ids.Count} templates.");
        OnTeamConfirmed?.Invoke(ids);
    }
}