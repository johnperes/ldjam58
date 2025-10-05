using UnityEngine;

public class Pot : MonoBehaviour
{
    private int deliveredSeeds = 0;
    public GameObject[] seeds;
    public PlayerController player;
    public Animator powersAnim;

    public void Add()
    {
        seeds[deliveredSeeds].SetActive(true);
        deliveredSeeds++;
        powersAnim.SetTrigger("addSeed");
        switch (deliveredSeeds)
        {
            case 2:
                player.jumpForce = 2.5f;
                break;
            case 4:
                player.shootForce = 2f;
                break;
            case 6:
                player.enableDoubleJump = true;
                break;
            case 8:
                player.IncreaseHealth();
                break;
            case 10:
                player.Win();
                break;
        }
    }
}
