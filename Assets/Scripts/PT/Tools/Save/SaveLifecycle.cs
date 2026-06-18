using UnityEngine;

namespace PT.Tools.Save
{
    public class SaveLifecycle : MonoBehaviour
    {
        private SaveManager _saveManager;

        public void Init(SaveManager saveManager)
        {
            _saveManager = saveManager;
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus) _saveManager?.Save();
        }
        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) _saveManager?.Save();
        }
        private void OnApplicationQuit()
        {
            _saveManager?.Save();
        }
    }
}