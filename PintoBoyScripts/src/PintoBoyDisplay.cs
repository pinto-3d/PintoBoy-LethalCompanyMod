using UnityEngine;

namespace PintoBoy.Assets.Scripts
{
    public class PintoBoyDisplay : MonoBehaviour
    {
        int timeToCheck = 30;
        float timer = 2f;
        Collider col;

        [SerializeField] public Camera camera;

        // Start is called before the first frame update
        void Awake()
        {
            transform.localScale = 1.0f / transform.lossyScale.x * Vector3.one;
            CheckColliders();
        }


        void Update()
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;
            }
            else
            {
                CheckColliders();
                timer = timeToCheck;
            }
        }

        void CheckColliders()
        {
            Debug.Log("PintoBoy Cam: checking if any PintoBoy Cams intersect with this one");
            Collider[] colliders = Physics.OverlapBox(transform.position, Vector3.one * 10);
            if (col == null)
            {
                col = GetComponent<Collider>();
            }
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i] != col)
                {
                    CheckCollider(colliders[i]);
                }
            }
        }

        void CheckCollider(Collider collision)
        {
            Debug.Log("PintoBoy Cam: moving to stop intersecting");
            if (collision.transform.position.x > transform.position.x)
            {
                float rand = Random.value;
                Vector3 position = transform.position + (Vector3.right * (-50 * Random.value));
                Debug.Log("PintoBoy Cam: moving "+ position);
                transform.position = position;
            }
            else
            {
                float rand = Random.value;
                Vector3 position = transform.position + (Vector3.right * (50 * Random.value));
                Debug.Log("PintoBoy Cam: moving " + position);
                transform.position = position;
            }
        }
    }
}
