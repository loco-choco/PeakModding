  class UIInputHandler : Zorro.Core.Singleton<UIInputHandler> {
    public System.Boolean confirmWasPressed;
    public System.Boolean cancelWasPressed;
    public System.Boolean tabLeftWasPressed;
    public System.Boolean tabRightWasPressed;
    public UnityEngine.InputSystem.InputAction action_confirm;
    public UnityEngine.InputSystem.InputAction action_cancel;
    public UnityEngine.InputSystem.InputAction action_tabLeft;
    public UnityEngine.InputSystem.InputAction action_tabRight;
    public UnityEngine.InputSystem.InputAction action_navigateWheel;
  }
