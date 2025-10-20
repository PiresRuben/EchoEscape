using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;
using TMPro;

public class InputRebindUI : MonoBehaviour
{
    [Header("Where to find the action")]
    [Tooltip("Référence vers PlayerInput (de préférence). Laisse vide si tu veux utiliser InputActionAsset ci-dessous.")]
    public PlayerInput playerInput;
    [Tooltip("Alternative si pas de PlayerInput assigné.")]
    public InputActionAsset actionsAsset;
    [Tooltip("Nom du map (ex: \"Player\").")]
    public string actionMap = "Player";
    [Tooltip("Nom de l’action (ex: \"Jump\" ou \"Move\").")]
    public string actionName = "Jump";
    [Tooltip("Pour une action composite (Move): laisse vide pour action simple; sinon mets \"up\", \"down\", \"left\" ou \"right\" (casse ignorée).")]
    public string compositePart = "";

    [Header("UI")]
    public Button button;               // le bouton cliquable
    public TMP_Text displayText;        // texte à l'intérieur du bouton
    [Tooltip("Texte affiché pendant l’attente d’une entrée clavier.")]
    public string waitingText = "Press any key...";

    [Header("Options")]
    [Tooltip("Filtrer sur le clavier uniquement (évite d’attraper MouseDelta, etc.).")]
    public bool keyboardOnly = true;
    [Tooltip("Sauvegarder les rebinds dans PlayerPrefs.")]
    public bool saveToPlayerPrefs = true;
    public string playerPrefsKey = "rebinds_json";

    InputAction _action;
    int _bindingIndex = -1;
    string _cachedDefaultPath;

    void Awake()
    {
        if (!button) button = GetComponent<Button>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(StartRebind);
    }


    InputActionAsset GetAsset()
    {
        // On ajoute des logs pour inspecter les variables
        Debug.Log($"-- Vérification dans GetAsset() pour {gameObject.name} --");
        Debug.Log($"La variable 'actionsAsset' est-elle nulle ? : {actionsAsset == null}");
        if (actionsAsset != null) Debug.Log($"   -> Nom de l'asset : {actionsAsset.name}");

        Debug.Log($"La variable 'playerInput' est-elle nulle ? : {playerInput == null}");
        if (playerInput != null) Debug.Log($"   -> Nom de l'objet PlayerInput : {playerInput.gameObject.name}");

        // On priorise la référence directe, qui est toujours sûre.
        if (actionsAsset != null)
            return actionsAsset;

        // En fallback, on essaie via le PlayerInput.
        if (playerInput != null && playerInput.actions != null)
            return playerInput.actions;

        // Si vraiment rien n'est trouvé, on retourne null.
        return null;
    }


    void ResolveAction()
    {
        var asset = GetAsset();
        if (asset == null)
        {
            // Ce message est plus clair car il vérifie les deux champs.
            Debug.LogError($"[RebindUI] Aucun PlayerInput VALIDE ou InputActionAsset n'est assigné sur l'objet {gameObject.name}. Vérifiez les références dans l'inspecteur.");
            return;
        }

        Debug.Log($"[RebindUI] Résolution action: map={actionMap}, action={actionName}, part={compositePart}");

        string fullPath = string.IsNullOrEmpty(actionMap) ? actionName : $"{actionMap}/{actionName}";
        _action = asset.FindAction(fullPath, throwIfNotFound: false);
        if (_action == null)
        {
            Debug.LogError($"[RebindUI] Action introuvable: \"{fullPath}\" dans l'asset {asset.name}.");
        }
        else
        {
            _cachedDefaultPath = _action.bindings.Count > 0 ? _action.bindings[0].path : null;
        }
    }


    void FindBindingIndex()
    {
        _bindingIndex = -1;
        if (_action == null) return;

        // Si partie composite spécifiée (up/down/left/right)
        if (!string.IsNullOrEmpty(compositePart))
        {
            var target = compositePart.ToLowerInvariant();
            for (int i = 0; i < _action.bindings.Count; i++)
            {
                var b = _action.bindings[i];
                if (b.isPartOfComposite && b.name.Equals(target, StringComparison.OrdinalIgnoreCase))
                {
                    _bindingIndex = i;
                    return;
                }
            }
        }
        else
        {
            // Sinon: premier binding non composite / non part-of-composite, idéalement clavier
            for (int i = 0; i < _action.bindings.Count; i++)
            {
                var b = _action.bindings[i];
                if (b.isComposite || b.isPartOfComposite) continue;
                if (!keyboardOnly || b.path.Contains("<Keyboard>"))
                {
                    _bindingIndex = i;
                    return;
                }
            }
        }

        if (_bindingIndex < 0)
            Debug.LogWarning($"[RebindUI] Aucun binding index trouvé pour {actionName} ({compositePart}).");
    }

    public void StartRebind()
    {
        if (_action == null || _bindingIndex < 0) return;

        button.interactable = false;
        var prevText = displayText ? displayText.text : "";
        if (displayText) displayText.text = waitingText;
        ForceLayout();

        _action.Disable();

        var op = _action.PerformInteractiveRebinding(_bindingIndex);

        if (keyboardOnly) op = op.WithControlsHavingToMatchPath("<Keyboard>");

        op = op
            .WithCancelingThrough("<Keyboard>/escape")
            .OnMatchWaitForAnother(0.05f)  // évite double-capture
            .OnComplete(o =>
            {
                o.Dispose();
                _action.Enable();
                SaveOverrides();
                UpdateBindingDisplay();
                button.interactable = true;
            })
            .OnCancel(o =>
            {
                o.Dispose();
                _action.Enable();
                if (displayText) displayText.text = prevText;
                button.interactable = true;
                ForceLayout();
            });

        op.Start();
    }

    void SaveOverrides()
    {
        if (!saveToPlayerPrefs) return;
        var asset = GetAsset();
        if (!asset) return;

        var json = asset.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(playerPrefsKey, json);
        PlayerPrefs.Save();
    }

    public void ResetToDefault()
    {
        if (_action == null) return;

        // Supprime tous les overrides de CETTE action
        _action.RemoveAllBindingOverrides();
        SaveOverrides();
        UpdateBindingDisplay();
    }

    void UpdateBindingDisplay()
    {
        if (displayText == null || _action == null || _bindingIndex < 0) return;

        var bind = _action.bindings[_bindingIndex];
        var path = bind.effectivePath; // si override, c'est celui-ci
        if (string.IsNullOrEmpty(path)) path = bind.path;

        var nice = InputControlPath.ToHumanReadableString(
            path,
            InputControlPath.HumanReadableStringOptions.OmitDevice);

        displayText.text = string.IsNullOrEmpty(nice) ? "Unbound" : nice;
        ForceLayout();
    }

    void ForceLayout()
    {
        // s'assure que le bouton/texte se redimensionne immédiatement
        if (displayText)
        {
            var rt = displayText.rectTransform;
            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
        }
        var brt = (button ? button.transform as RectTransform : null);
        if (brt) LayoutRebuilder.ForceRebuildLayoutImmediate(brt);
    }

    void OnEnable()
    {
        Debug.Log($"===== OnEnable() appelé pour l'objet : {gameObject.name} ====="); // <--- AJOUTEZ CECI

        ResolveAction();

        if (_action == null || GetAsset() == null)
        {
            Debug.LogWarning("[RebindUI] Annulé : action ou asset introuvable.");
            return;
        }

        FindBindingIndex();
        UpdateBindingDisplay();

        if (saveToPlayerPrefs && PlayerPrefs.HasKey(playerPrefsKey))
        {
            var json = PlayerPrefs.GetString(playerPrefsKey, "");
            if (!string.IsNullOrEmpty(json))
            {
                GetAsset().LoadBindingOverridesFromJson(json);
                UpdateBindingDisplay();
            }
        }
    }

}
