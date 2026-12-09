using UnityEngine;

public class PlayerAnime : MonoBehaviour
{
    private Player player;
    private Animator anime;

    private void Start()
    {
        player = GetComponent<Player>();
        anime = GetComponent<Animator>();
    }

    private void Update()
    {
        if (player == null) return;

        if (anime != null)
        {
            if (player.Direction.sqrMagnitude > 0)
            {
                anime.SetInteger("transition", 1);
            }
            else
            {
                anime.SetInteger("transition", 0);
            }
        }

        if (player.Direction.x > 0.05f)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
        else if (player.Direction.x < -0.05f)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
    }
}
