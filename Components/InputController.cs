using Godot;

[GlobalClass]
public partial class InputController : Node
{
    public struct InputState
    {
        public bool down, justPressed, justReleased, hasPressBeenClaimed;
    };
    
    public InputState primary;
    public InputState secondary;
    public InputState special; //The characters special ability that changes based on class.
    public InputState jump;
    public InputState dash;
    public InputState crouch;
    public InputState moveForward;
    public InputState moveBackward;
    public InputState moveRight;
    public InputState moveLeft;
    public float xMovement, zMovement;

    public InputController()
    {

    }

    public void CheckPlayerInputs()
    {
        CalculateInput(ref primary, "Primary");
        CalculateInput(ref secondary, "Secondary");
        CalculateInput(ref special, "Special");
        CalculateInput(ref moveForward, "Forward");
        CalculateInput(ref moveBackward, "Back");
        CalculateInput(ref moveLeft, "Left");
        CalculateInput(ref moveRight, "Right");
        CalculateInput(ref jump, "Jump");
        CalculateInput(ref dash, "Dash");
        CalculateInput(ref crouch, "Crouch");

        xMovement = Input.GetAxis("Right", "Left");
        zMovement = Input.GetAxis("Back", "Forward");
    }
    /*
    public void CheckNPCInputs()
    {
        //for now AI_Inputs is the exact same as the player inputs.
        primary = CalculateInput(primary, "Primary");
        secondary = CalculateInput(secondary, "Secondary");
        special = CalculateInput(special, "Special");
        moveForward = CalculateInput(moveForward, "Forward");
        moveBackward = CalculateInput(moveBackward, "Back");
        moveLeft = CalculateInput(moveLeft, "Left");
        moveRight = CalculateInput(moveRight, "Right");
        jump = CalculateInput(jump, "Jump");
        dash = CalculateInput(dash, "Dash");
        crouch = CalculateInput(crouch, "Crouch");

        xMovement = Input.GetAxis("Right", "Left");
        zMovement = Input.GetAxis("Back", "Forward");
    }
    */
    private InputState CalculateInput(ref InputState input, string inputName)
    {
        input.down = Input.IsActionPressed(inputName);
        input.justPressed = Input.IsActionJustPressed(inputName);
        input.justReleased = Input.IsActionJustReleased(inputName);

        if (input.justReleased) input.hasPressBeenClaimed = false;

        return input;
    }
}
