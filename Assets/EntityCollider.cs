using UnityEngine;

public class EntityCollider : MonoBehaviour
{
    private void Start()
    {
        Collider2D myCol = GetComponent<Collider2D>();

        // tags to ignore collisions with
        string[] ignoreTags = {"Entity","Wall"}; 
        foreach (string tag in ignoreTags)
        {
            GameObject[] objects = GameObject.FindGameObjectsWithTag(tag);
            foreach (GameObject obj in objects)
            {
                Collider2D objCol = obj.GetComponent<Collider2D>();
                if (objCol != null)
                {
                    Physics2D.IgnoreCollision(myCol, objCol);
                }
            }
        }





        // GameObject[] walls = GameObject.FindGameObjectsWithTag("Wall");

        // foreach (GameObject wall in walls)
        // {
        //     Collider2D wallCol = wall.GetComponent<Collider2D>();
        //     if (wallCol != null)
        //     {
        //         Physics2D.IgnoreCollision(myCol, wallCol);
        //     }
        // }
    }
}
