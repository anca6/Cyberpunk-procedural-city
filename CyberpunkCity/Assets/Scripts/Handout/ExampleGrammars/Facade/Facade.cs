using UnityEngine;

namespace Demo {
	public class Facade : Shape {
        //remembers the original height so we know which layer is the ground floor
        int initialHeight = 0;

        public int HeightRemaining;
		public int Width;

		public void Initialize(int pHeightRemaining, int pWidth, int pInitialHeight = -1) {
            HeightRemaining =pHeightRemaining;
			Width=pWidth;

            //if this is the lowest layer store the initial height
            if (pInitialHeight == -1)
            {
                initialHeight = pHeightRemaining;
            }
            else
            {
                initialHeight = pInitialHeight;
            }
        }

		protected override void Execute() {
            DeleteGenerated();

            //pulling wall styles from the Building's district
            var holder = GetComponentInParent<DistrictHolder>();
            var styles = (holder != null && holder.district != null) ? holder.district.wallPrefabs : new GameObject[0];


            if (initialHeight == 0)
            {
                initialHeight = HeightRemaining;
            }

            if (HeightRemaining<=0)
				return;

            bool isGroundFloor = (HeightRemaining == initialHeight);
            bool isTopFloor = (HeightRemaining == 1);

            Row wall = CreateSymbol<Row>("wall");
			wall.Initialize(Width, styles, Vector3.forward, isGroundFloor, isTopFloor);
			wall.Generate(buildDelay);

			Facade nextLayer = CreateSymbol<Facade>("facade", new Vector3(0, 1, 0));
			nextLayer.Initialize(HeightRemaining-1, Width, initialHeight);
			nextLayer.Generate(buildDelay);
		}
	}
}

