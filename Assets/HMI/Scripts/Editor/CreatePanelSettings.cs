using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace HMI.Scripts.Editor
{
    public class CreatePanelSettings
    {
        /// <summary>
        /// Adds a menu item in Unity under Tools -> HMI -> Create Panel Settings.
        /// Programmatically instantiates and configures a PanelSettings asset for the widescreen dashboard UI.
        /// </summary>
        [MenuItem("Tools/HMI/Create Panel Settings")]
        public static void Create()
        {
            // Create target folder if it doesn't exist
            if (!AssetDatabase.IsValidFolder("Assets/HMI/UI"))
            {
                AssetDatabase.CreateFolder("Assets/HMI", "UI");
            }

            // Instantiate a standard Panel Settings object
            PanelSettings settings = ScriptableObject.CreateInstance<PanelSettings>();

            // Configure scale settings for widescreen dashboard HMI
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1920, 1080);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            settings.match = 0.5f; // Balance width/height scaling

            // Save to the UI folder
            string assetPath = "Assets/HMI/UI/HMI_PanelSettings.asset";
            
            // Delete the old one if it exists to avoid conflicts
            AssetDatabase.DeleteAsset(assetPath);
            
            AssetDatabase.CreateAsset(settings, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[HMI Editor] Successfully created Panel Settings asset at: {assetPath}");
        }
    }
}
