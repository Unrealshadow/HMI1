using UnityEngine;
using UnityEngine.UIElements;
using HMI.Scripts.Models;

namespace HMI.Scripts.Simulation
{
    /// <summary>
    /// Simulates vehicle telemetry and inputs to drive the HMI model data.
    /// Scales acceleration by Drive Mode and deceleration/battery recovery by Regenerative Braking Level.
    /// </summary>
    public class VehicleSimulator : MonoBehaviour
    {
        [Header("Base Settings")]
        [SerializeField] private float baseMaxSpeed = 180f;
        [SerializeField] private float baseAccelerationRate = 20f;
        [SerializeField] private float baseBrakeRate = 40f;
        [SerializeField] private float baseCoastRate = 5f;
        [SerializeField] private float baseBatteryDischargeMultiplier = 0.005f;

        // Exposed model instance that the UI will bind to
        public VehicleStateModel State { get; private set; }

        private void Start()
        {
            // Initialize the model state
            State = new VehicleStateModel
            {
                Speed = 0f,
                BatteryPercentage = 1.0f,
                CurrentGear = Gear.P,
                CurrentDriveMode = DriveMode.Normal,
                RegenLevel = RegenLevel.Low,
                SteeringMode = SteeringMode.Standard,
                IsLeftIndicatorActive = false,
                IsRightIndicatorActive = false
            };

            State.propertyChanged += OnVehiclePropertyChanged;
            
            Debug.Log("[HMI Simulator] Initialized. Press W/S to drive. Configure Drive options on the dashboard UI.");
        }

        private void OnDestroy()
        {
            if (State != null)
            {
                State.propertyChanged -= OnVehiclePropertyChanged;
            }
        }

        private void Update()
        {
            HandleGearShifting();
            HandlePhysics();
            HandleIndicators();
        }

        private void HandleGearShifting()
        {
            if (State.Speed > 0.01f) return;

            if (Input.GetKeyDown(KeyCode.Alpha1)) State.CurrentGear = Gear.P;
            if (Input.GetKeyDown(KeyCode.Alpha2)) State.CurrentGear = Gear.R;
            if (Input.GetKeyDown(KeyCode.Alpha3)) State.CurrentGear = Gear.N;
            if (Input.GetKeyDown(KeyCode.Alpha4)) State.CurrentGear = Gear.D;
        }

        private void HandlePhysics()
        {
            // 1. Scale physics parameters dynamically based on selected Drive Mode
            float activeMaxSpeed = baseMaxSpeed;
            float activeAccelerationRate = baseAccelerationRate;
            float activeDischargeMultiplier = baseBatteryDischargeMultiplier;

            switch (State.CurrentDriveMode)
            {
                case DriveMode.Eco:
                    activeMaxSpeed = 100f;
                    activeAccelerationRate = baseAccelerationRate * 0.6f;
                    activeDischargeMultiplier = baseBatteryDischargeMultiplier * 0.5f;
                    break;
                case DriveMode.Sport:
                    activeMaxSpeed = 220f;
                    activeAccelerationRate = baseAccelerationRate * 1.8f;
                    activeDischargeMultiplier = baseBatteryDischargeMultiplier * 2.0f;
                    break;
                case DriveMode.Custom:
                    activeMaxSpeed = 140f;
                    activeAccelerationRate = baseAccelerationRate * 1.0f;
                    activeDischargeMultiplier = baseBatteryDischargeMultiplier * 1.0f;
                    break;
                case DriveMode.Normal:
                default:
                    activeMaxSpeed = baseMaxSpeed;
                    activeAccelerationRate = baseAccelerationRate;
                    activeDischargeMultiplier = baseBatteryDischargeMultiplier;
                    break;
            }

            // 2. Scale deceleration based on Regenerative Braking Level
            float activeCoastRate = baseCoastRate;
            float regenBatteryRecoveryFactor = 0f;

            switch (State.RegenLevel)
            {
                case RegenLevel.Medium:
                    activeCoastRate = 12f; // Noticeable drag on throttle release
                    regenBatteryRecoveryFactor = 0.002f; // Standard energy recovery
                    break;
                case RegenLevel.High:
                    activeCoastRate = 22f; // Heavy drag (One-pedal driving)
                    regenBatteryRecoveryFactor = 0.006f; // High energy recovery
                    break;
                case RegenLevel.Low:
                default:
                    activeCoastRate = baseCoastRate; // Smooth sailing coasting
                    regenBatteryRecoveryFactor = 0f; // No active recovery
                    break;
            }

            // 3. Drive controls calculations
            float targetSpeed = 0f;
            float currentRate = activeCoastRate;
            float verticalInput = Input.GetAxisRaw("Vertical");
            bool isCoasting = false;

            if (State.CurrentGear == Gear.D)
            {
                if (verticalInput > 0)
                {
                    targetSpeed = activeMaxSpeed;
                    currentRate = activeAccelerationRate;
                }
                else if (verticalInput < 0)
                {
                    targetSpeed = 0f;
                    currentRate = baseBrakeRate;
                }
                else
                {
                    targetSpeed = 0f;
                    currentRate = activeCoastRate;
                    isCoasting = true;
                }
            }
            else if (State.CurrentGear == Gear.R)
            {
                if (verticalInput > 0)
                {
                    targetSpeed = 0f;
                    currentRate = baseBrakeRate;
                }
                else if (verticalInput < 0)
                {
                    targetSpeed = 30f;
                    currentRate = activeAccelerationRate;
                }
                else
                {
                    targetSpeed = 0f;
                    currentRate = activeCoastRate;
                    isCoasting = true;
                }
            }
            else
            {
                targetSpeed = 0f;
                currentRate = baseCoastRate;
                isCoasting = true;
            }

            // Smoothly interpolate the speed
            State.Speed = Mathf.MoveTowards(State.Speed, targetSpeed, currentRate * Time.deltaTime);

            // 4. Battery discharge / recovery
            if (State.Speed > 0.1f)
            {
                if (isCoasting && regenBatteryRecoveryFactor > 0f)
                {
                    // Regenerative Braking recovers battery!
                    float recovery = (State.Speed / activeMaxSpeed) * regenBatteryRecoveryFactor * Time.deltaTime;
                    State.BatteryPercentage = Mathf.Clamp01(State.BatteryPercentage + recovery);
                }
                else
                {
                    // Normal driving discharges battery
                    float discharge = (State.Speed / activeMaxSpeed) * activeDischargeMultiplier * Time.deltaTime;
                    State.BatteryPercentage = Mathf.Clamp01(State.BatteryPercentage - discharge);
                }
            }
        }

        private void HandleIndicators()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                State.IsLeftIndicatorActive = !State.IsLeftIndicatorActive;
                if (State.IsLeftIndicatorActive) State.IsRightIndicatorActive = false;
            }
            if (Input.GetKeyDown(KeyCode.E))
            {
                State.IsRightIndicatorActive = !State.IsRightIndicatorActive;
                if (State.IsRightIndicatorActive) State.IsLeftIndicatorActive = false;
            }
        }

        private void OnVehiclePropertyChanged(object sender, BindablePropertyChangedEventArgs e)
        {
            switch (e.propertyName)
            {
                case nameof(VehicleStateModel.CurrentDriveMode):
                    Debug.Log($"[Simulator] Physics updated to Drive Mode: {State.CurrentDriveMode}");
                    break;
                case nameof(VehicleStateModel.RegenLevel):
                    Debug.Log($"[Simulator] Regen Braking updated to: {State.RegenLevel}");
                    break;
                case nameof(VehicleStateModel.SteeringMode):
                    Debug.Log($"[Simulator] Steering Feedback updated to: {State.SteeringMode}");
                    break;
            }
        }
    }
}