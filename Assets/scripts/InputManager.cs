namespace DefaultNamespace
{
    public class InputManager
    {
        private InputActions _inputActions;
        private static InputManager _instance = null;
        public static InputActions.PlayerActions Player => Instance._inputActions.Player;
        public static InputActions.UIActions UI => Instance._inputActions.UI;

        public static InputManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new InputManager();
                }

                return _instance;
            }
        }

        private InputManager()
        {
            _inputActions = new InputActions();
        }
    }
}