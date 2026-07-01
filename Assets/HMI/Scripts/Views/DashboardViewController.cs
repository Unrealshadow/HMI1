using UnityEngine;
using UnityEngine.UIElements;
using HMI.Scripts.Simulation;
using HMI.Scripts.Models;
using HMI.Scripts.Core;
using System.Collections.Generic;

namespace HMI.Scripts.Views
{
    [RequireComponent(typeof(UIDocument))]
    public class DashboardViewController : MonoBehaviour
    {
        [Header("Data Source")]
        [SerializeField] private VehicleSimulator simulator;

        private UIDocument _uiDocument;
        private bool _isUIInitialized = false;
        
        // UI Screens cache (Routing Viewports)
        private VisualElement _viewControl;
        private VisualElement _viewSetting;
        private VisualElement _viewLight;
        private VisualElement _viewDrive;
        private VisualElement _viewADAS;
        private VisualElement _viewSecurity;
        
        // UI Elements cache (HUD & Performance)
        private Label _speedLabel;
        private Label _gearLabel;
        private VisualElement _leftIndicator;
        private VisualElement _rightIndicator;
        private VisualElement _batteryFill;
        private Label _batteryText;
        
        // Sidebar Buttons cache
        private Button _btnControl;
        private Button _btnSetting;
        private Button _btnLight;
        private Button _btnDrive;
        private Button _btnADAS;
        private Button _btnSecurity;
        private List<Button> _allMenuButtons;

        // Drive Mode Buttons cache (Control Screen)
        private Button _btnModeNor;
        private Button _btnModeEco;
        private Button _btnModeSpo;
        private Button _btnModeCus;
        private List<Button> _allModeButtons;

        // Settings Screen Elements cache
        private SliderInt _sliderBrightness;
        private SliderInt _sliderVolume;
        private Toggle _toggleLaneAssist;
        private VisualElement _brightnessDimmer;

        // Lighting Screen Elements cache
        private Button _btnDomeLight;
        private Button _btnLightAuto;
        private Button _btnLightOn;
        private Button _btnLightOff;
        private List<Button> _allHeadlightButtons;
        
        private Button _btnAmbientCyan;
        private Button _btnAmbientRed;
        private Button _btnAmbientGreen;
        private Button _btnAmbientPurple;
        private List<Button> _allAmbientButtons;

        // Drive Config Screen Elements cache
        private Button _btnRegenLow;
        private Button _btnRegenMed;
        private Button _btnRegenHigh;
        private List<Button> _allRegenButtons;

        private Button _btnSteerComfort;
        private Button _btnSteerStandard;
        private Button _btnSteerSport;
        private List<Button> _allSteerButtons;

        // ADAS Screen Elements cache
        private Button _btnColLow;
        private Button _btnColMed;
        private Button _btnColHigh;
        private List<Button> _allColButtons;
        private Toggle _toggleLaneChange;
        private Toggle _toggleBlindSpot;

        // Security Screen Elements cache
        private Toggle _toggleSentry;
        private Toggle _toggleSpeedAlert;
        private Button _btnValetMode;

        // Localization UI Labels cache (General UI)
        private Label _userNameLabel;
        private Label _controlText;
        private Label _settingText;
        private Label _lightText;
        private Label _driveText;
        private Label _adasText;
        private Label _securityText;
        private Label _tooltipText;
        
        // Localization UI Labels cache (Settings Screen)
        private Label _settingsHeader;
        private Label _brightnessLabel;
        private Label _volumeLabel;
        private Label _laneAssistLabel;

        // Localization UI Labels cache (Lights Screen)
        private Label _lightsHeader;
        private Label _domeLightLabel;
        private Label _headlightsLabel;
        private Label _ambientLabel;

        // Localization UI Labels cache (Drive Screen)
        private Label _driveHeader;
        private Label _regenLabel;
        private Label _steerLabel;

        // Localization UI Labels cache (ADAS Screen)
        private Label _adasHeader;
        private Label _colLabel;
        private Label _laneChangeLabel;
        private Label _blindSpotLabel;

        // Localization UI Labels cache (Security Screen)
        private Label _securityHeader;
        private Label _sentryLabel;
        private Label _speedAlertLabel;
        private Label _valetLabel;

        private void Start()
        {
            _uiDocument = GetComponent<UIDocument>();

            if (simulator == null)
            {
                Debug.LogError("[HMI View] Vehicle Simulator reference is missing on the View Controller!");
                return;
            }

            TryInitializeUI();
            BindDataSource();
        }

        private void OnDestroy()
        {
            if (simulator != null && simulator.State != null)
            {
                simulator.State.propertyChanged -= OnVehiclePropertyChanged;
            }
            
            LocalizationManager.OnLanguageChanged -= UpdateLocalizations;
            UnbindNavigationEvents();
            UnbindDriveModeEvents();
            UnbindSettingsEvents();
            UnbindLightsEvents();
            UnbindDriveConfigEvents();
            UnbindADASEvents();
            UnbindSecurityEvents();
        }

        private void TryInitializeUI()
        {
            var root = _uiDocument.rootVisualElement;
            if (root == null || root.childCount == 0) return;

            // Cache HUD elements
            _speedLabel = root.Q<Label>("SpeedLabel");
            _gearLabel = root.Q<Label>("GearLabel");
            _leftIndicator = root.Q<VisualElement>("LeftIndicator");
            _rightIndicator = root.Q<VisualElement>("RightIndicator");
            _batteryFill = root.Q<VisualElement>("BatteryFill");
            _batteryText = root.Q<Label>("BatteryText");

            // Cache Viewports
            _viewControl = root.Q<VisualElement>("ViewControl");
            _viewSetting = root.Q<VisualElement>("ViewSetting");
            _viewLight = root.Q<VisualElement>("ViewLight");
            _viewDrive = root.Q<VisualElement>("ViewDrive");
            _viewADAS = root.Q<VisualElement>("ViewADAS");
            _viewSecurity = root.Q<VisualElement>("ViewSecurity");

            // Cache Sidebar Buttons
            _btnControl = root.Q<Button>("BtnControl");
            _btnSetting = root.Q<Button>("BtnSetting");
            _btnLight = root.Q<Button>("BtnLight");
            _btnDrive = root.Q<Button>("BtnDrive");
            _btnADAS = root.Q<Button>("BtnADAS");
            _btnSecurity = root.Q<Button>("BtnSecurity");
            
            _allMenuButtons = new List<Button> { _btnControl, _btnSetting, _btnLight, _btnDrive, _btnADAS, _btnSecurity };

            // Cache Drive Mode Buttons (Control Screen)
            _btnModeNor = root.Q<Button>("BtnModeNor");
            _btnModeEco = root.Q<Button>("BtnModeEco");
            _btnModeSpo = root.Q<Button>("BtnModeSpo");
            _btnModeCus = root.Q<Button>("BtnModeCus");
            
            _allModeButtons = new List<Button> { _btnModeNor, _btnModeEco, _btnModeSpo, _btnModeCus };

            // Cache Settings Interactive Controls
            _sliderBrightness = root.Q<SliderInt>("SliderBrightness");
            _sliderVolume = root.Q<SliderInt>("SliderVolume");
            _toggleLaneAssist = root.Q<Toggle>("ToggleLaneAssist");
            _brightnessDimmer = root.Q<VisualElement>("BrightnessDimmer");

            // Cache Lighting Screen Controls
            _btnDomeLight = _viewLight?.Q<Button>("BtnDomeLight");
            _btnLightAuto = _viewLight?.Q<Button>("BtnLightAuto");
            _btnLightOn = _viewLight?.Q<Button>("BtnLightOn");
            _btnLightOff = _viewLight?.Q<Button>("BtnLightOff");
            
            _allHeadlightButtons = new List<Button> { _btnLightAuto, _btnLightOn, _btnLightOff };

            _btnAmbientCyan = _viewLight?.Q<Button>("BtnAmbientCyan");
            _btnAmbientRed = _viewLight?.Q<Button>("BtnAmbientRed");
            _btnAmbientGreen = _viewLight?.Q<Button>("BtnAmbientGreen");
            _btnAmbientPurple = _viewLight?.Q<Button>("BtnAmbientPurple");
            
            _allAmbientButtons = new List<Button> { _btnAmbientCyan, _btnAmbientRed, _btnAmbientGreen, _btnAmbientPurple };

            // Cache Drive Config Screen Controls
            _btnRegenLow = _viewDrive?.Q<Button>("BtnRegenLow");
            _btnRegenMed = _viewDrive?.Q<Button>("BtnRegenMed");
            _btnRegenHigh = _viewDrive?.Q<Button>("BtnRegenHigh");
            
            _allRegenButtons = new List<Button> { _btnRegenLow, _btnRegenMed, _btnRegenHigh };

            _btnSteerComfort = _viewDrive?.Q<Button>("BtnSteerComfort");
            _btnSteerStandard = _viewDrive?.Q<Button>("BtnSteerStandard");
            _btnSteerSport = _viewDrive?.Q<Button>("BtnSteerSport");
            
            _allSteerButtons = new List<Button> { _btnSteerComfort, _btnSteerStandard, _btnSteerSport };

            // Cache ADAS Screen Controls
            _btnColLow = _viewADAS?.Q<Button>("BtnColLow");
            _btnColMed = _viewADAS?.Q<Button>("BtnColMed");
            _btnColHigh = _viewADAS?.Q<Button>("BtnColHigh");
            _allColButtons = new List<Button> { _btnColLow, _btnColMed, _btnColHigh };
            _toggleLaneChange = _viewADAS?.Q<Toggle>("ToggleLaneChange");
            _toggleBlindSpot = _viewADAS?.Q<Toggle>("ToggleBlindSpot");

            // Cache Security Screen Controls
            _toggleSentry = _viewSecurity?.Q<Toggle>("ToggleSentry");
            _toggleSpeedAlert = _viewSecurity?.Q<Toggle>("ToggleSpeedAlert");
            _btnValetMode = _viewSecurity?.Q<Button>("BtnValetMode");

            // Cache Localization Texts (General UI)
            _userNameLabel = root.Q<Label>("UserNameLabel");
            _controlText = _btnControl?.Q<Label>(className: "menu-button-text");
            _settingText = _btnSetting?.Q<Label>(className: "menu-button-text");
            _lightText = _btnLight?.Q<Label>(className: "menu-button-text");
            _driveText = _btnDrive?.Q<Label>(className: "menu-button-text");
            _adasText = _btnADAS?.Q<Label>(className: "menu-button-text");
            _securityText = _btnSecurity?.Q<Label>(className: "menu-button-text");
            _tooltipText = root.Q<VisualElement>(className: "tooltip-card")?.Q<Label>(className: "tooltip-text");

            // Cache Localization Texts (Settings Screen)
            _settingsHeader = _viewSetting?.Q<Label>(className: "header-title");
            var settingsLabels = _viewSetting?.Query<Label>().ToList();
            if (settingsLabels != null && settingsLabels.Count > 1)
            {
                _brightnessLabel = settingsLabels[1];
                if (settingsLabels.Count > 2) _volumeLabel = settingsLabels[2];
                if (settingsLabels.Count > 3) _laneAssistLabel = settingsLabels[3];
            }

            // Cache Localization Texts (Lights Screen)
            var lightsLabels = _viewLight?.Query<Label>().ToList();
            if (lightsLabels != null && lightsLabels.Count > 1)
            {
                _lightsHeader = lightsLabels[0];
                _domeLightLabel = lightsLabels[1];
                if (lightsLabels.Count > 2) _headlightsLabel = lightsLabels[2];
                if (lightsLabels.Count > 6) _ambientLabel = lightsLabels[6];
            }

            // Cache Localization Texts (Drive Screen)
            var driveLabels = _viewDrive?.Query<Label>().ToList();
            if (driveLabels != null && driveLabels.Count > 1)
            {
                _driveHeader = driveLabels[0];
                _regenLabel = driveLabels[1];
                if (driveLabels.Count > 5) _steerLabel = driveLabels[5];
            }

            // Cache Localization Texts (ADAS Screen)
            var adasLabels = _viewADAS?.Query<Label>().ToList();
            if (adasLabels != null && adasLabels.Count > 1)
            {
                _adasHeader = adasLabels[0];
                _colLabel = adasLabels[1];
                if (adasLabels.Count > 5) _laneChangeLabel = adasLabels[5];
                if (adasLabels.Count > 6) _blindSpotLabel = adasLabels[6];
            }

            // Cache Localization Texts (Security Screen)
            var securityLabels = _viewSecurity?.Query<Label>().ToList();
            if (securityLabels != null && securityLabels.Count > 1)
            {
                _securityHeader = securityLabels[0];
                _sentryLabel = securityLabels[1];
                if (securityLabels.Count > 2) _speedAlertLabel = securityLabels[2];
                if (securityLabels.Count > 3) _valetLabel = securityLabels[3];
            }

            // Bind Events
            BindNavigationEvents();
            BindDriveModeEvents();
            BindSettingsEvents();
            BindLightsEvents();
            BindDriveConfigEvents();
            BindADASEvents();
            BindSecurityEvents();

            // Bind the language toggle
            var langButton = root.Q<Button>("BtnLanguage");
            if (langButton != null)
            {
                langButton.clicked += OnLanguageToggleClicked;
            }

            LocalizationManager.OnLanguageChanged += UpdateLocalizations;
            
            _isUIInitialized = true;
            UpdateLocalizations();
            
            if (_sliderBrightness != null)
            {
                SetBrightness(_sliderBrightness.value);
            }
        }

        private void BindNavigationEvents()
        {
            if (_btnControl != null) _btnControl.clicked += () => SwitchScreen(ScreenView.Control, _btnControl);
            if (_btnSetting != null) _btnSetting.clicked += () => SwitchScreen(ScreenView.Setting, _btnSetting);
            if (_btnLight != null) _btnLight.clicked += () => SwitchScreen(ScreenView.Light, _btnLight);
            if (_btnDrive != null) _btnDrive.clicked += () => SwitchScreen(ScreenView.Drive, _btnDrive);
            if (_btnADAS != null) _btnADAS.clicked += () => SwitchScreen(ScreenView.ADAS, _btnADAS);
            if (_btnSecurity != null) _btnSecurity.clicked += () => SwitchScreen(ScreenView.Security, _btnSecurity);
        }

        private void UnbindNavigationEvents()
        {
            var root = _uiDocument?.rootVisualElement;
            if (root != null)
            {
                var langButton = root.Q<Button>("BtnLanguage");
                if (langButton != null) langButton.clicked -= OnLanguageToggleClicked;
            }
        }

        private void BindDriveModeEvents()
        {
            if (_btnModeNor != null) _btnModeNor.clicked += () => SetDriveMode(DriveMode.Normal);
            if (_btnModeEco != null) _btnModeEco.clicked += () => SetDriveMode(DriveMode.Eco);
            if (_btnModeSpo != null) _btnModeSpo.clicked += () => SetDriveMode(DriveMode.Sport);
            if (_btnModeCus != null) _btnModeCus.clicked += () => SetDriveMode(DriveMode.Custom);
        }

        private void UnbindDriveModeEvents()
        {
        }

        private void BindSettingsEvents()
        {
            if (_sliderBrightness != null) _sliderBrightness.RegisterValueChangedCallback(OnBrightnessSliderChanged);
            if (_sliderVolume != null) _sliderVolume.RegisterValueChangedCallback(OnVolumeSliderChanged);
            if (_toggleLaneAssist != null) _toggleLaneAssist.RegisterValueChangedCallback(OnLaneAssistToggled);
        }

        private void UnbindSettingsEvents()
        {
            if (_sliderBrightness != null) _sliderBrightness.UnregisterValueChangedCallback(OnBrightnessSliderChanged);
            if (_sliderVolume != null) _sliderVolume.UnregisterValueChangedCallback(OnVolumeSliderChanged);
            if (_toggleLaneAssist != null) _toggleLaneAssist.UnregisterValueChangedCallback(OnLaneAssistToggled);
        }

        private void BindLightsEvents()
        {
            if (_btnDomeLight != null) _btnDomeLight.clicked += ToggleDomeLightMode;
            if (_btnLightAuto != null) _btnLightAuto.clicked += () => SetHeadlightMode(LightMode.Auto);
            if (_btnLightOn != null) _btnLightOn.clicked += () => SetHeadlightMode(LightMode.On);
            if (_btnLightOff != null) _btnLightOff.clicked += () => SetHeadlightMode(LightMode.Off);

            if (_btnAmbientCyan != null) _btnAmbientCyan.clicked += () => SetAmbientColor(new Color(0.4f, 0.99f, 0.95f));
            if (_btnAmbientRed != null) _btnAmbientRed.clicked += () => SetAmbientColor(new Color(0.91f, 0.3f, 0.24f));
            if (_btnAmbientGreen != null) _btnAmbientGreen.clicked += () => SetAmbientColor(new Color(0.18f, 0.8f, 0.44f));
            if (_btnAmbientPurple != null) _btnAmbientPurple.clicked += () => SetAmbientColor(new Color(0.61f, 0.35f, 0.71f));
        }

        private void UnbindLightsEvents()
        {
            if (_btnDomeLight != null) _btnDomeLight.clicked -= ToggleDomeLightMode;
        }

        private void BindDriveConfigEvents()
        {
            if (_btnRegenLow != null) _btnRegenLow.clicked += () => SetRegenLevel(RegenLevel.Low);
            if (_btnRegenMed != null) _btnRegenMed.clicked += () => SetRegenLevel(RegenLevel.Medium);
            if (_btnRegenHigh != null) _btnRegenHigh.clicked += () => SetRegenLevel(RegenLevel.High);

            if (_btnSteerComfort != null) _btnSteerComfort.clicked += () => SetSteeringMode(SteeringMode.Comfort);
            if (_btnSteerStandard != null) _btnSteerStandard.clicked += () => SetSteeringMode(SteeringMode.Standard);
            if (_btnSteerSport != null) _btnSteerSport.clicked += () => SetSteeringMode(SteeringMode.Sport);
        }

        private void UnbindDriveConfigEvents()
        {
        }

        private void BindADASEvents()
        {
            if (_btnColLow != null) _btnColLow.clicked += () => SetCollisionSensitivity(ADASSensitivity.Low);
            if (_btnColMed != null) _btnColMed.clicked += () => SetCollisionSensitivity(ADASSensitivity.Medium);
            if (_btnColHigh != null) _btnColHigh.clicked += () => SetCollisionSensitivity(ADASSensitivity.High);

            if (_toggleLaneChange != null) _toggleLaneChange.RegisterValueChangedCallback(evt => simulator.State.IsAutoLaneChangeEnabled = evt.newValue);
            if (_toggleBlindSpot != null) _toggleBlindSpot.RegisterValueChangedCallback(evt => simulator.State.IsBlindSpotEnabled = evt.newValue);
        }

        private void UnbindADASEvents()
        {
        }

        private void BindSecurityEvents()
        {
            if (_toggleSentry != null) _toggleSentry.RegisterValueChangedCallback(evt => simulator.State.IsSentryModeEnabled = evt.newValue);
            if (_toggleSpeedAlert != null) _toggleSpeedAlert.RegisterValueChangedCallback(evt => simulator.State.IsSpeedAlertEnabled = evt.newValue);
            if (_btnValetMode != null) _btnValetMode.clicked += ToggleValetMode;
        }

        private void UnbindSecurityEvents()
        {
            if (_btnValetMode != null) _btnValetMode.clicked -= ToggleValetMode;
        }

        private enum ScreenView
        {
            Control,
            Setting,
            Light,
            Drive,
            ADAS,
            Security
        }

        private void SwitchScreen(ScreenView view, Button clickedButton)
        {
            if (!_isUIInitialized) return;

            foreach (var btn in _allMenuButtons)
            {
                if (btn != null) btn.RemoveFromClassList("menu-button-active");
            }
            clickedButton?.AddToClassList("menu-button-active");

            if (_viewControl != null) _viewControl.style.display = view == ScreenView.Control ? DisplayStyle.Flex : DisplayStyle.None;
            if (_viewSetting != null) _viewSetting.style.display = view == ScreenView.Setting ? DisplayStyle.Flex : DisplayStyle.None;
            if (_viewLight != null) _viewLight.style.display = view == ScreenView.Light ? DisplayStyle.Flex : DisplayStyle.None;
            if (_viewDrive != null) _viewDrive.style.display = view == ScreenView.Drive ? DisplayStyle.Flex : DisplayStyle.None;
            if (_viewADAS != null) _viewADAS.style.display = view == ScreenView.ADAS ? DisplayStyle.Flex : DisplayStyle.None;
            if (_viewSecurity != null) _viewSecurity.style.display = view == ScreenView.Security ? DisplayStyle.Flex : DisplayStyle.None;
            
            Debug.Log($"[HMI Navigation] Routed screen view to: {view}");
        }

        private void SetDriveMode(DriveMode mode)
        {
            if (simulator != null && simulator.State != null)
            {
                simulator.State.CurrentDriveMode = mode;
            }
        }

        private void OnBrightnessSliderChanged(ChangeEvent<int> evt)
        {
            SetBrightness(evt.newValue);
        }

        private void SetBrightness(int value)
        {
            if (_brightnessDimmer != null)
            {
                float alpha = (100f - value) / 100f * 0.82f;
                _brightnessDimmer.style.backgroundColor = new Color(0, 0, 0, alpha);
            }
        }

        private void OnVolumeSliderChanged(ChangeEvent<int> evt)
        {
            float normalizedVolume = evt.newValue / 10f;
            AudioListener.volume = normalizedVolume;
        }

        private void OnLaneAssistToggled(ChangeEvent<bool> evt)
        {
            Debug.Log($"[HMI Settings] Lane Keep Assist active: {evt.newValue}");
        }

        private void ToggleDomeLightMode()
        {
            if (simulator == null || simulator.State == null) return;

            DomeLightMode nextMode;
            switch (simulator.State.DomeLightMode)
            {
                case DomeLightMode.Auto:
                    nextMode = DomeLightMode.On;
                    break;
                case DomeLightMode.On:
                    nextMode = DomeLightMode.Off;
                    break;
                case DomeLightMode.Off:
                default:
                    nextMode = DomeLightMode.Auto;
                    break;
            }

            simulator.State.DomeLightMode = nextMode;
        }

        private void SetHeadlightMode(LightMode mode)
        {
            if (simulator != null && simulator.State != null)
            {
                simulator.State.HeadlightMode = mode;
            }
        }

        private void SetAmbientColor(Color color)
        {
            if (simulator != null && simulator.State != null)
            {
                simulator.State.AmbientColor = color;
            }
        }

        private void SetRegenLevel(RegenLevel level)
        {
            if (simulator != null && simulator.State != null)
            {
                simulator.State.RegenLevel = level;
            }
        }

        private void SetSteeringMode(SteeringMode mode)
        {
            if (simulator != null && simulator.State != null)
            {
                simulator.State.SteeringMode = mode;
            }
        }

        private void SetCollisionSensitivity(ADASSensitivity sensitivity)
        {
            if (simulator != null && simulator.State != null)
            {
                simulator.State.CollisionSensitivity = sensitivity;
            }
        }

        private void ToggleValetMode()
        {
            if (simulator != null && simulator.State != null)
            {
                simulator.State.IsValetModeActive = !simulator.State.IsValetModeActive;
            }
        }

        private void UpdateDomeLightUI(DomeLightMode mode)
        {
            if (_btnDomeLight == null) return;
            string localizedMode = LocalizationManager.GetString(mode.ToString().ToUpper());
            _btnDomeLight.text = localizedMode;
        }

        private void UpdateHeadlightsUI(LightMode mode)
        {
            if (!_isUIInitialized) return;

            foreach (var btn in _allHeadlightButtons)
            {
                if (btn != null) btn.RemoveFromClassList("mode-item-active");
            }

            switch (mode)
            {
                case LightMode.Auto:
                    _btnLightAuto?.AddToClassList("mode-item-active");
                    break;
                case LightMode.On:
                    _btnLightOn?.AddToClassList("mode-item-active");
                    break;
                case LightMode.Off:
                    _btnLightOff?.AddToClassList("mode-item-active");
                    break;
            }
        }

        private void UpdateAmbientColorUI(Color color)
        {
            if (!_isUIInitialized) return;

            foreach (var btn in _allAmbientButtons)
            {
                if (btn != null) btn.RemoveFromClassList("indicator-active");
            }

            if (color == new Color(0.4f, 0.99f, 0.95f)) _btnAmbientCyan?.AddToClassList("indicator-active");
            else if (color == new Color(0.91f, 0.3f, 0.24f)) _btnAmbientRed?.AddToClassList("indicator-active");
            else if (color == new Color(0.18f, 0.8f, 0.44f)) _btnAmbientGreen?.AddToClassList("indicator-active");
            else if (color == new Color(0.61f, 0.35f, 0.71f)) _btnAmbientPurple?.AddToClassList("indicator-active");

            var bottomDock = _uiDocument?.rootVisualElement?.Q<VisualElement>(className: "bottom-dock");
            if (bottomDock != null)
            {
                Color glowColor = new Color(color.r, color.g, color.b, 0.25f);
                bottomDock.style.borderTopColor = new StyleColor(color);
                bottomDock.style.borderTopWidth = 2f;
                bottomDock.style.backgroundColor = new StyleColor(glowColor);
            }
        }

        private void UpdateRegenUI(RegenLevel level)
        {
            if (!_isUIInitialized) return;

            foreach (var btn in _allRegenButtons)
            {
                if (btn != null) btn.RemoveFromClassList("mode-item-active");
            }

            switch (level)
            {
                case RegenLevel.Low:
                    _btnRegenLow?.AddToClassList("mode-item-active");
                    break;
                case RegenLevel.Medium:
                    _btnRegenMed?.AddToClassList("mode-item-active");
                    break;
                case RegenLevel.High:
                    _btnRegenHigh?.AddToClassList("mode-item-active");
                    break;
            }
        }

        private void UpdateSteeringUI(SteeringMode mode)
        {
            if (!_isUIInitialized) return;

            foreach (var btn in _allSteerButtons)
            {
                if (btn != null) btn.RemoveFromClassList("mode-item-active");
            }

            switch (mode)
            {
                case SteeringMode.Comfort:
                    _btnSteerComfort?.AddToClassList("mode-item-active");
                    break;
                case SteeringMode.Standard:
                    _btnSteerStandard?.AddToClassList("mode-item-active");
                    break;
                case SteeringMode.Sport:
                    _btnSteerSport?.AddToClassList("mode-item-active");
                    break;
            }
        }

        private void UpdateCollisionUI(ADASSensitivity sensitivity)
        {
            if (!_isUIInitialized) return;

            foreach (var btn in _allColButtons)
            {
                if (btn != null) btn.RemoveFromClassList("mode-item-active");
            }

            switch (sensitivity)
            {
                case ADASSensitivity.Low:
                    _btnColLow?.AddToClassList("mode-item-active");
                    break;
                case ADASSensitivity.Medium:
                    _btnColMed?.AddToClassList("mode-item-active");
                    break;
                case ADASSensitivity.High:
                    _btnColHigh?.AddToClassList("mode-item-active");
                    break;
            }
            Debug.Log($"[HMI ADAS] Collision sensitivity updated to: {sensitivity}");
        }

        private void UpdateValetModeUI(bool active)
        {
            if (_btnValetMode == null) return;
            string statusKey = active ? "ON" : "OFF";
            _btnValetMode.text = LocalizationManager.GetString(statusKey);
            Debug.Log($"[HMI Security] Valet Mode active: {active}");
        }

        private void UpdateDriveModeUI(DriveMode mode)
        {
            if (!_isUIInitialized) return;

            foreach (var btn in _allModeButtons)
            {
                if (btn != null) btn.RemoveFromClassList("mode-item-active");
            }

            switch (mode)
            {
                case DriveMode.Normal:
                    _btnModeNor?.AddToClassList("mode-item-active");
                    break;
                case DriveMode.Eco:
                    _btnModeEco?.AddToClassList("mode-item-active");
                    break;
                case DriveMode.Sport:
                    _btnModeSpo?.AddToClassList("mode-item-active");
                    break;
                case DriveMode.Custom:
                    _btnModeCus?.AddToClassList("mode-item-active");
                    break;
            }
        }

        private void BindDataSource()
        {
            if (simulator != null && simulator.State != null)
            {
                if (!_isUIInitialized)
                {
                    TryInitializeUI();
                }

                simulator.State.propertyChanged += OnVehiclePropertyChanged;
                UpdateSpeed(simulator.State.Speed);
                UpdateGear(simulator.State.CurrentGear);
                UpdateBattery(simulator.State.BatteryPercentage);
                UpdateDriveModeUI(simulator.State.CurrentDriveMode);
                UpdateDomeLightUI(simulator.State.DomeLightMode);
                UpdateHeadlightsUI(simulator.State.HeadlightMode);
                UpdateAmbientColorUI(simulator.State.AmbientColor);
                UpdateRegenUI(simulator.State.RegenLevel);
                UpdateSteeringUI(simulator.State.SteeringMode);
                UpdateCollisionUI(simulator.State.CollisionSensitivity);
                UpdateValetModeUI(simulator.State.IsValetModeActive);
                UpdateIndicators();
            }
            else
            {
                Debug.LogWarning("[HMI View] Simulator State not ready. Retrying in 100ms...");
                Invoke(nameof(BindDataSource), 0.1f);
            }
        }

        private void OnVehiclePropertyChanged(object sender, BindablePropertyChangedEventArgs e)
        {
            if (!_isUIInitialized) return;

            var state = simulator.State;
            switch (e.propertyName)
            {
                case nameof(VehicleStateModel.Speed):
                    UpdateSpeed(state.Speed);
                    break;
                case nameof(VehicleStateModel.CurrentGear):
                    UpdateGear(state.CurrentGear);
                    break;
                case nameof(VehicleStateModel.BatteryPercentage):
                    UpdateBattery(state.BatteryPercentage);
                    break;
                case nameof(VehicleStateModel.CurrentDriveMode):
                    UpdateDriveModeUI(state.CurrentDriveMode);
                    break;
                case nameof(VehicleStateModel.DomeLightMode):
                    UpdateDomeLightUI(state.DomeLightMode);
                    break;
                case nameof(VehicleStateModel.HeadlightMode):
                    UpdateHeadlightsUI(state.HeadlightMode);
                    break;
                case nameof(VehicleStateModel.AmbientColor):
                    UpdateAmbientColorUI(state.AmbientColor);
                    break;
                case nameof(VehicleStateModel.RegenLevel):
                    UpdateRegenUI(state.RegenLevel);
                    break;
                case nameof(VehicleStateModel.SteeringMode):
                    UpdateSteeringUI(state.SteeringMode);
                    break;
                case nameof(VehicleStateModel.CollisionSensitivity):
                    UpdateCollisionUI(state.CollisionSensitivity);
                    break;
                case nameof(VehicleStateModel.IsValetModeActive):
                    UpdateValetModeUI(state.IsValetModeActive);
                    break;
                case nameof(VehicleStateModel.IsLeftIndicatorActive):
                case nameof(VehicleStateModel.IsRightIndicatorActive):
                    UpdateIndicators();
                    break;
            }
        }

        private void OnLanguageToggleClicked()
        {
            LocalizationManager.ToggleLanguage();
        }

        private void UpdateLocalizations()
        {
            var root = _uiDocument?.rootVisualElement;
            if (root == null || root.childCount == 0) return;

            if (_userNameLabel != null) _userNameLabel.text = LocalizationManager.GetString("Hi, Rosen");
            if (_controlText != null) _controlText.text = LocalizationManager.GetString("Control");
            if (_settingText != null) _settingText.text = LocalizationManager.GetString("Setting");
            if (_lightText != null) _lightText.text = LocalizationManager.GetString("Light");
            if (_driveText != null) _driveText.text = LocalizationManager.GetString("Drive");
            if (_adasText != null) _adasText.text = LocalizationManager.GetString("ADAS");
            if (_securityText != null) _securityText.text = LocalizationManager.GetString("Security");
            if (_tooltipText != null) _tooltipText.text = LocalizationManager.GetString("Switch to normal mode.");

            if (_settingsHeader != null) _settingsHeader.text = LocalizationManager.GetString("SYSTEM SETTINGS");
            if (_brightnessLabel != null) _brightnessLabel.text = LocalizationManager.GetString("Display Brightness");
            if (_volumeLabel != null) _volumeLabel.text = LocalizationManager.GetString("System Volume");
            if (_laneAssistLabel != null) _laneAssistLabel.text = LocalizationManager.GetString("Lane Keep Assist");

            if (_lightsHeader != null) _lightsHeader.text = LocalizationManager.GetString("LIGHTING CONTROL");
            if (_domeLightLabel != null) _domeLightLabel.text = LocalizationManager.GetString("Cabin Dome Light");
            if (_headlightsLabel != null) _headlightsLabel.text = LocalizationManager.GetString("Headlights Mode");
            if (_ambientLabel != null) _ambientLabel.text = LocalizationManager.GetString("Ambient Light Color");

            if (_driveHeader != null) _driveHeader.text = LocalizationManager.GetString("DRIVING CONFIGURATION");
            if (_regenLabel != null) _regenLabel.text = LocalizationManager.GetString("Regenerative Braking");
            if (_steerLabel != null) _steerLabel.text = LocalizationManager.GetString("Steering Feel");

            if (_adasHeader != null) _adasHeader.text = LocalizationManager.GetString("ADAS SYSTEM");
            if (_colLabel != null) _colLabel.text = LocalizationManager.GetString("Collision Warning");
            if (_laneChangeLabel != null) _laneChangeLabel.text = LocalizationManager.GetString("Auto Lane Change");
            if (_blindSpotLabel != null) _blindSpotLabel.text = LocalizationManager.GetString("Blind Spot Monitor");

            if (_securityHeader != null) _securityHeader.text = LocalizationManager.GetString("SECURITY & SAFETY");
            if (_sentryLabel != null) _sentryLabel.text = LocalizationManager.GetString("Sentry Mode");
            if (_speedAlertLabel != null) _speedAlertLabel.text = LocalizationManager.GetString("Speed Limit Warning");
            if (_valetLabel != null) _valetLabel.text = LocalizationManager.GetString("Valet Mode");

            // Localize subscreen buttons
            if (_btnRegenLow != null) _btnRegenLow.text = LocalizationManager.GetString("LOW");
            if (_btnRegenMed != null) _btnRegenMed.text = LocalizationManager.GetString("MEDIUM");
            if (_btnRegenHigh != null) _btnRegenHigh.text = LocalizationManager.GetString("HIGH");
            
            if (_btnSteerComfort != null) _btnSteerComfort.text = LocalizationManager.GetString("COMFORT");
            if (_btnSteerStandard != null) _btnSteerStandard.text = LocalizationManager.GetString("STANDARD");
            if (_btnSteerSport != null) _btnSteerSport.text = LocalizationManager.GetString("SPORT");

            if (_btnColLow != null) _btnColLow.text = LocalizationManager.GetString("LOW");
            if (_btnColMed != null) _btnColMed.text = LocalizationManager.GetString("MEDIUM");
            if (_btnColHigh != null) _btnColHigh.text = LocalizationManager.GetString("HIGH");

            if (simulator != null && simulator.State != null)
            {
                UpdateDomeLightUI(simulator.State.DomeLightMode);
                UpdateValetModeUI(simulator.State.IsValetModeActive);
            }
        }

        private void UpdateSpeed(float speed)
        {
            if (_speedLabel != null)
            {
                _speedLabel.text = Mathf.RoundToInt(speed).ToString();
            }
        }

        private void UpdateGear(Gear gear)
        {
            if (_gearLabel != null)
            {
                string p = gear == Gear.P ? "<color=#1a1a1a>P</color>" : "<color=#7a7a85>P</color>";
                string r = gear == Gear.R ? "<color=#1a1a1a>R</color>" : "<color=#7a7a85>R</color>";
                string n = gear == Gear.N ? "<color=#1a1a1a>N</color>" : "<color=#7a7a85>N</color>";
                string d = gear == Gear.D ? "<color=#1a1a1a>D</color>" : "<color=#7a7a85>D</color>";
                _gearLabel.text = $"{p}  {r}  {n}  {d}";
            }
        }

        private void UpdateBattery(float percentage)
        {
            if (_batteryFill != null)
            {
                _batteryFill.style.width = new Length(percentage * 100f, LengthUnit.Percent);
            }
            if (_batteryText != null)
            {
                _batteryText.text = $"{Mathf.RoundToInt(percentage * 100f)}%";
            }
        }

        private void UpdateIndicators()
        {
            if (!_isUIInitialized) return;
            
            var state = simulator.State;
            if (_leftIndicator != null)
            {
                _leftIndicator.style.opacity = state.IsLeftIndicatorActive ? 1.0f : 0.15f;
            }
            if (_rightIndicator != null)
            {
                _rightIndicator.style.opacity = state.IsRightIndicatorActive ? 1.0f : 0.15f;
            }
        }
    }
}
