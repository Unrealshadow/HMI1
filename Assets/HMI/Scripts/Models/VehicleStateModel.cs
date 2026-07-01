using HMI.Scripts.Core;
using Unity.Properties;
using UnityEngine;

namespace HMI.Scripts.Models
{
    public enum Gear
    {
        P, R, N, D
    }

    public enum DriveMode
    {
        Normal,
        Eco,
        Sport,
        Custom
    }

    public enum LightMode
    {
        Auto,
        On,
        Off
    }

    public enum DomeLightMode
    {
        Auto,
        On,
        Off
    }

    public enum RegenLevel
    {
        Low,
        Medium,
        High
    }

    public enum SteeringMode
    {
        Comfort,
        Standard,
        Sport
    }

    public enum ADASSensitivity
    {
        Low,
        Medium,
        High
    }

    public class VehicleStateModel : ObservableObject
    {
        private float _speed;
        private float _batteryPercentage;
        private Gear _currentGear;
        private DriveMode _currentDriveMode;
        private LightMode _headlightMode;
        private DomeLightMode _domeLightMode;
        private Color _ambientColor;
        private RegenLevel _regenLevel;
        private SteeringMode _steeringMode;
        
        // ADAS Settings
        private ADASSensitivity _collisionSensitivity;
        private bool _isAutoLaneChangeEnabled;
        private bool _isBlindSpotEnabled;

        // Security Settings
        private bool _isSentryModeEnabled;
        private bool _isSpeedAlertEnabled;
        private bool _isValetModeActive;

        private bool _isLeftIndicatorActive;
        private bool _isRightIndicatorActive;

        [CreateProperty]
        public float Speed
        {
            get => _speed;
            set => SetProperty(ref _speed, value);
        }

        [CreateProperty]
        public float BatteryPercentage
        {
            get => _batteryPercentage;
            set => SetProperty(ref _batteryPercentage, value);
        }

        [CreateProperty]
        public Gear CurrentGear
        {
            get => _currentGear;
            set => SetProperty(ref _currentGear, value);
        }

        [CreateProperty]
        public DriveMode CurrentDriveMode
        {
            get => _currentDriveMode;
            set => SetProperty(ref _currentDriveMode, value);
        }

        [CreateProperty]
        public LightMode HeadlightMode
        {
            get => _headlightMode;
            set => SetProperty(ref _headlightMode, value);
        }

        [CreateProperty]
        public DomeLightMode DomeLightMode
        {
            get => _domeLightMode;
            set => SetProperty(ref _domeLightMode, value);
        }

        [CreateProperty]
        public Color AmbientColor
        {
            get => _ambientColor;
            set => SetProperty(ref _ambientColor, value);
        }

        [CreateProperty]
        public RegenLevel RegenLevel
        {
            get => _regenLevel;
            set => SetProperty(ref _regenLevel, value);
        }

        [CreateProperty]
        public SteeringMode SteeringMode
        {
            get => _steeringMode;
            set => SetProperty(ref _steeringMode, value);
        }

        [CreateProperty]
        public ADASSensitivity CollisionSensitivity
        {
            get => _collisionSensitivity;
            set => SetProperty(ref _collisionSensitivity, value);
        }

        [CreateProperty]
        public bool IsAutoLaneChangeEnabled
        {
            get => _isAutoLaneChangeEnabled;
            set => SetProperty(ref _isAutoLaneChangeEnabled, value);
        }

        [CreateProperty]
        public bool IsBlindSpotEnabled
        {
            get => _isBlindSpotEnabled;
            set => SetProperty(ref _isBlindSpotEnabled, value);
        }

        [CreateProperty]
        public bool IsSentryModeEnabled
        {
            get => _isSentryModeEnabled;
            set => SetProperty(ref _isSentryModeEnabled, value);
        }

        [CreateProperty]
        public bool IsSpeedAlertEnabled
        {
            get => _isSpeedAlertEnabled;
            set => SetProperty(ref _isSpeedAlertEnabled, value);
        }

        [CreateProperty]
        public bool IsValetModeActive
        {
            get => _isValetModeActive;
            set => SetProperty(ref _isValetModeActive, value);
        }

        [CreateProperty]
        public bool IsLeftIndicatorActive
        {
            get => _isLeftIndicatorActive;
            set => SetProperty(ref _isLeftIndicatorActive, value);
        }

        [CreateProperty]
        public bool IsRightIndicatorActive
        {
            get => _isRightIndicatorActive;
            set => SetProperty(ref _isRightIndicatorActive, value);
        }
    }
}
