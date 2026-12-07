using UnityEngine;

namespace MSP2050.Scripts
{
    [CreateAssetMenu(fileName = "CELSettingsAsset", menuName ="MSP2050/CELSettings")]
    public class CELSettingsAsset : ScriptableObject
    {
        public Color grey_centerpoint_color;
		public Color green_centerpoint_color;
		public Sprite grey_centerpoint_sprite;
		public Sprite green_centerpoint_sprite;
		public float grey_centerpoint_size = 1f;
		public float green_centerpoint_size = 1f;
    }
}