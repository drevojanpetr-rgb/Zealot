using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    // Put ur shit here including controls

    //STATES
    public bool isDashing = false;
 



  

    //dash
    public KeyCode playerDashKey = KeyCode.LeftShift;
    public bool playerHasDash = false;
    public short playerDashCount = 0;
    public float playerLastDashTime = 0;

    public short dashSpeed = 20;
    public double dashDuration = 0.3;
    public short dashCount = 1;
    public float dashCooldown = 3;

}
