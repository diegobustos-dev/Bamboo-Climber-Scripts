using UnityEngine;

namespace Background_Sprites
{
    public class LaneManager : MonoBehaviour
    {
        [Header("Lanes")]
        [SerializeField] private Transform[] lanes;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float despawnDistance = 15f;
    
        private float _laneHeight;
        void Start()
        {
            if (lanes.Length > 0)
            {
                SpriteRenderer sr =  lanes[0].GetChild(0).GetComponent<SpriteRenderer>();
                _laneHeight = sr.bounds.size.y;
                for(int i = 0; i < lanes.Length; i++)
                {
                    lanes[i].position = new Vector3(lanes[i].position.x, lanes[0].position.y + (_laneHeight * i), lanes[i].position.z);
                }
            }
        }

        void Update()
        {
            foreach (var t in lanes)
            {
                if (t.position.y < cameraTransform.position.y - despawnDistance)
                {
                    float moveAmount = _laneHeight * lanes.Length;

                    Vector3 newPos = t.position;
                    newPos.y += moveAmount;
                    t.position = newPos;
                }
            }
        }
    }
}
