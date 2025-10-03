using UnityEngine;

namespace Demo
{
    public class Row : Shape
    {
        public int Number;
        public GameObject[] prefabs = null;
        public Vector3 direction;

        public bool IsGroundFloor = false;
        public bool IsTopFloor = false;

        public void Initialize(int Number, GameObject[] pPrefabs, Vector3 dir = new Vector3(), bool isGround = false, bool isTop = false)
        {
            this.Number = Number;

            prefabs = (GameObject[])pPrefabs.Clone();

            if (dir.magnitude != 0)
            {
                direction = dir;
            }
            else
            {
                direction = new Vector3(0, 0, 1);
            }

            IsGroundFloor = isGround;
            IsTopFloor = isTop;
        }

        protected override void Execute()
        {
            if (Number <= 0 || prefabs == null || prefabs.Length == 0)
                return;

            var param = Root.GetComponent<FacadeParameters>();
            int[] pattern = null;
            if (param != null)
            {
                pattern = param.wallPattern;
            }

            for (int i = 0; i < Number; i++)
            {            // spawn the prefabs
                         // Choose a prefab index, either...
                int index = 0;
                if (pattern != null && pattern.Length > 0)
                { // ...given by the pattern from FacadeParameters, or ...
                    index = pattern[i % pattern.Length] % prefabs.Length;
                }
                else
                { // ...(pseudo-)randomly chosen.
                    index = RandomInt(prefabs.Length);
                }

                if (!IsGroundFloor && index == 0)
                {
                    //choosing a non-zero prefab instead
                    index = RandomInt(prefabs.Length - 1) + 1;
                }

                //spawning the prefab, using i and the direction vector to determine the position:
                GameObject go = SpawnPrefab(
                     prefabs[index],
                     direction * (i - (Number - 1) / 2f)
                 );

              
            }
        }
    }
}
