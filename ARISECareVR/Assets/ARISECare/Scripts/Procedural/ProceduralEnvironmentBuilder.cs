using UnityEngine;
using ARISECare.Interaction;
using ARISECare.NPC;

namespace ARISECare.Procedural
{
    public class ProceduralEnvironmentBuilder : MonoBehaviour
    {
        [Header("Materials (Assigned or Procedurally Generated)")]
        [SerializeField] private Material woodMaterial;
        [SerializeField] private Material cushionSageMaterial;
        [SerializeField] private Material stoneFloorMaterial;
        [SerializeField] private Material waterMaterial;
        [SerializeField] private Material foliageMaterial;
        [SerializeField] private Material glowOrbMaterial;

        [Header("Room Layout Dimensions")]
        [SerializeField] private float roomFloorRadius = 16f;
        [SerializeField] private float pavilionRadius = 6.5f;
        [SerializeField] private int pavilionPillarCount = 8;
        [SerializeField] private float circleRadius = 3.2f;
        [SerializeField] private int chairCount = 8;

        private void Awake()
        {
            EnsureMaterials();
            BuildCalmRoomEnvironment();
        }

        private void EnsureMaterials()
        {
            Shader standardShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            if (woodMaterial == null)
            {
                woodMaterial = new Material(standardShader) { name = "Mat_WarmWood", color = new Color(0.65f, 0.45f, 0.30f) };
            }
            if (cushionSageMaterial == null)
            {
                cushionSageMaterial = new Material(standardShader) { name = "Mat_CushionSage", color = new Color(0.48f, 0.62f, 0.52f) };
            }
            if (stoneFloorMaterial == null)
            {
                stoneFloorMaterial = new Material(standardShader) { name = "Mat_StoneFloor", color = new Color(0.88f, 0.86f, 0.82f) };
            }
            if (waterMaterial == null)
            {
                waterMaterial = new Material(standardShader) { name = "Mat_PondWater", color = new Color(0.25f, 0.55f, 0.65f, 0.75f) };
            }
            if (foliageMaterial == null)
            {
                foliageMaterial = new Material(standardShader) { name = "Mat_Foliage", color = new Color(0.35f, 0.55f, 0.35f) };
            }
            if (glowOrbMaterial == null)
            {
                glowOrbMaterial = new Material(standardShader) { name = "Mat_BreathingGlow", color = new Color(0.48f, 0.75f, 0.58f) };
            }
        }

        public void BuildCalmRoomEnvironment()
        {
            GameObject envRoot = new GameObject("Environment_CalmRoom");
            envRoot.transform.SetParent(transform);

            // 1. Foundation Floor
            CreateFloor(envRoot.transform);

            // 2. Counselling Pavilion (Columns & Domed Ring)
            CreatePavilion(envRoot.transform);

            // 3. Circular Therapy Circle (8 Chairs in Circle)
            CreateTherapyCircle(envRoot.transform);

            // 4. Central Breathing Garden & Orb
            CreateBreathingGarden(envRoot.transform);

            // 5. East Terrace Mood Garden
            CreateMoodGarden(envRoot.transform);

            // 6. South Reflection Pond
            CreateReflectionPond(envRoot.transform);

            // 7. Ambient Trees & Greenery
            CreateBotanicalDecor(envRoot.transform);

            // 8. Session Board
            CreateSessionBoard(envRoot.transform);

            // 9. Soft Lighting
            CreateLighting(envRoot.transform);

            Debug.Log("[ProceduralEnvironmentBuilder] Complete 3D Virtual Calm Room generated successfully.");
        }

        private void CreateFloor(Transform parent)
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            floor.name = "Pavilion_StoneFloor";
            floor.transform.SetParent(parent);
            floor.transform.position = new Vector3(0, -0.1f, 0);
            floor.transform.localScale = new Vector3(roomFloorRadius * 2, 0.2f, roomFloorRadius * 2);
            floor.GetComponent<Renderer>().material = stoneFloorMaterial;
        }

        private void CreatePavilion(Transform parent)
        {
            GameObject pavilion = new GameObject("CounsellingPavilion");
            pavilion.transform.SetParent(parent);

            // 8 Pillars
            for (int i = 0; i < pavilionPillarCount; i++)
            {
                float angle = i * (360f / pavilionPillarCount) * Mathf.Deg2Rad;
                float x = Mathf.Sin(angle) * pavilionRadius;
                float z = Mathf.Cos(angle) * pavilionRadius;

                GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pillar.name = $"Pillar_{i + 1}";
                pillar.transform.SetParent(pavilion.transform);
                pillar.transform.position = new Vector3(x, 2.2f, z);
                pillar.transform.localScale = new Vector3(0.35f, 2.2f, 0.35f);
                pillar.GetComponent<Renderer>().material = woodMaterial;
            }

            // Roof ring
            GameObject roofRing = new GameObject("Roof_TimberBeam");
            roofRing.transform.SetParent(pavilion.transform);
            roofRing.transform.position = new Vector3(0, 4.4f, 0);
            var mf = roofRing.AddComponent<MeshFilter>();
            var mr = roofRing.AddComponent<MeshRenderer>();
            mf.mesh = ProceduralMeshUtility.CreateCylinder(pavilionRadius + 0.3f, 0.4f, 32);
            mr.material = woodMaterial;
        }

        private void CreateTherapyCircle(Transform parent)
        {
            GameObject circleRoot = new GameObject("TherapyCircle_Seating");
            circleRoot.transform.SetParent(parent);

            for (int i = 0; i < chairCount; i++)
            {
                float angle = i * (360f / chairCount) * Mathf.Deg2Rad;
                float x = Mathf.Sin(angle) * circleRadius;
                float z = Mathf.Cos(angle) * circleRadius;

                GameObject chair = new GameObject($"TherapyChair_{i + 1}");
                chair.transform.SetParent(circleRoot.transform);
                chair.transform.position = new Vector3(x, 0, z);
                chair.transform.rotation = Quaternion.LookRotation(new Vector3(-x, 0, -z)); // Face circle center

                // Seat Cushion
                GameObject cushion = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cushion.name = "Cushion";
                cushion.transform.SetParent(chair.transform);
                cushion.transform.localPosition = new Vector3(0, 0.35f, 0);
                cushion.transform.localScale = new Vector3(0.7f, 0.15f, 0.65f);
                cushion.GetComponent<Renderer>().material = cushionSageMaterial;

                // Chair Backrest
                GameObject backrest = GameObject.CreatePrimitive(PrimitiveType.Cube);
                backrest.name = "Backrest";
                backrest.transform.SetParent(chair.transform);
                backrest.transform.localPosition = new Vector3(0, 0.7f, -0.3f);
                backrest.transform.localScale = new Vector3(0.68f, 0.55f, 0.1f);
                backrest.GetComponent<Renderer>().material = cushionSageMaterial;

                // Wood Legs
                GameObject legs = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                legs.name = "WoodBase";
                legs.transform.SetParent(chair.transform);
                legs.transform.localPosition = new Vector3(0, 0.15f, 0);
                legs.transform.localScale = new Vector3(0.6f, 0.15f, 0.6f);
                legs.GetComponent<Renderer>().material = woodMaterial;

                // Add interactive chair component
                var chairScript = chair.AddComponent<TherapyChairInteractable>();
                var boxCol = chair.AddComponent<BoxCollider>();
                boxCol.center = new Vector3(0, 0.5f, 0);
                boxCol.size = new Vector3(0.8f, 1.0f, 0.8f);
            }
        }

        private void CreateBreathingGarden(Transform parent)
        {
            GameObject breathingRoot = new GameObject("BreathingGarden_Center");
            breathingRoot.transform.SetParent(parent);
            breathingRoot.transform.position = new Vector3(0, 0, 0);

            // Planter Bed Base
            GameObject planter = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            planter.name = "PlanterBase";
            planter.transform.SetParent(breathingRoot.transform);
            planter.transform.position = new Vector3(0, 0.15f, 0);
            planter.transform.localScale = new Vector3(2.2f, 0.15f, 2.2f);
            planter.GetComponent<Renderer>().material = stoneFloorMaterial;

            // Breathing Orb Object
            GameObject orbObj = new GameObject("BreathingOrb");
            orbObj.transform.SetParent(breathingRoot.transform);
            orbObj.transform.position = new Vector3(0, 1.6f, 0);

            var mf = orbObj.AddComponent<MeshFilter>();
            var mr = orbObj.AddComponent<MeshRenderer>();
            mf.mesh = ProceduralMeshUtility.CreateSphere(0.6f, 20, 24);
            mr.material = glowOrbMaterial;

            var orbScript = orbObj.AddComponent<BreathingOrbController>();
            var sphereCol = orbObj.AddComponent<SphereCollider>();
            sphereCol.radius = 0.8f;
        }

        private void CreateMoodGarden(Transform parent)
        {
            GameObject moodRoot = new GameObject("MoodGarden_EastTerrace");
            moodRoot.transform.SetParent(parent);
            moodRoot.transform.position = new Vector3(9f, 0, 2f);

            // Altar table
            GameObject table = GameObject.CreatePrimitive(PrimitiveType.Cube);
            table.name = "MoodTable";
            table.transform.SetParent(moodRoot.transform);
            table.transform.position = new Vector3(9f, 0.45f, 2f);
            table.transform.localScale = new Vector3(3.2f, 0.8f, 1.2f);
            table.GetComponent<Renderer>().material = woodMaterial;

            // Add MoodGardenManager
            var mgr = moodRoot.AddComponent<MoodGardenManager>();

            // 4 Mood Cards
            MoodType[] moods = new MoodType[] { MoodType.Peaceful, MoodType.Grounded, MoodType.Reflective, MoodType.Hopeful };
            string[] titles = new string[] { "Peaceful", "Grounded", "Reflective", "Hopeful" };
            Color[] colors = new Color[]
            {
                new Color(0.48f, 0.62f, 0.52f),
                new Color(0.38f, 0.65f, 0.67f),
                new Color(0.55f, 0.52f, 0.68f),
                new Color(0.85f, 0.72f, 0.45f)
            };

            for (int i = 0; i < moods.Length; i++)
            {
                GameObject card = GameObject.CreatePrimitive(PrimitiveType.Cube);
                card.name = $"MoodCard_{titles[i]}";
                card.transform.SetParent(moodRoot.transform);
                card.transform.position = new Vector3(7.8f + (i * 0.8f), 0.95f, 2f);
                card.transform.localScale = new Vector3(0.4f, 0.05f, 0.55f);
                card.transform.rotation = Quaternion.Euler(20f, 0, 0);

                Material cardMat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"))
                {
                    color = colors[i]
                };
                card.GetComponent<Renderer>().material = cardMat;

                var cardScript = card.AddComponent<InteractiveMoodCard>();
            }
        }

        private void CreateReflectionPond(Transform parent)
        {
            GameObject pondRoot = new GameObject("ReflectionPond_South");
            pondRoot.transform.SetParent(parent);
            pondRoot.transform.position = new Vector3(0, 0, -10f);

            // Water surface
            GameObject water = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            water.name = "Pond_WaterSurface";
            water.transform.SetParent(pondRoot.transform);
            water.transform.position = new Vector3(0, 0.02f, -10f);
            water.transform.localScale = new Vector3(7f, 0.05f, 5f);
            water.GetComponent<Renderer>().material = waterMaterial;

            // Stepping Stones
            for (int i = -2; i <= 2; i++)
            {
                GameObject stone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                stone.name = $"SteppingStone_{i}";
                stone.transform.SetParent(pondRoot.transform);
                stone.transform.position = new Vector3(i * 1.2f, 0.06f, -10f + (Mathf.Sin(i) * 0.4f));
                stone.transform.localScale = new Vector3(0.7f, 0.08f, 0.7f);
                stone.GetComponent<Renderer>().material = stoneFloorMaterial;
            }
        }

        private void CreateBotanicalDecor(Transform parent)
        {
            GameObject floraRoot = new GameObject("Botanical_Greenery");
            floraRoot.transform.SetParent(parent);

            // Stylized trees around perimeter
            float[] treeAngles = new float[] { 30f, 75f, 150f, 210f, 280f, 330f };
            foreach (float deg in treeAngles)
            {
                float rad = deg * Mathf.Deg2Rad;
                Vector3 treePos = new Vector3(Mathf.Sin(rad) * 12.5f, 0, Mathf.Cos(rad) * 12.5f);

                GameObject tree = new GameObject($"Tree_{Mathf.RoundToInt(deg)}");
                tree.transform.SetParent(floraRoot.transform);
                tree.transform.position = treePos;

                // Trunk
                GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Trunk";
                trunk.transform.SetParent(tree.transform);
                trunk.transform.localPosition = new Vector3(0, 1.8f, 0);
                trunk.transform.localScale = new Vector3(0.4f, 1.8f, 0.4f);
                trunk.GetComponent<Renderer>().material = woodMaterial;

                // Foliage Spheres
                GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                canopy.name = "Canopy";
                canopy.transform.SetParent(tree.transform);
                canopy.transform.localPosition = new Vector3(0, 3.8f, 0);
                canopy.transform.localScale = new Vector3(2.8f, 2.4f, 2.8f);
                canopy.GetComponent<Renderer>().material = foliageMaterial;
            }
        }

        private void CreateSessionBoard(Transform parent)
        {
            GameObject boardObj = new GameObject("SessionBoard");
            boardObj.transform.SetParent(parent);
            boardObj.transform.position = new Vector3(-6.5f, 0, 0);
            boardObj.transform.rotation = Quaternion.Euler(0, 90f, 0);

            // Stand Pillars
            GameObject leftPost = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            leftPost.transform.SetParent(boardObj.transform);
            leftPost.transform.localPosition = new Vector3(-1.2f, 1.4f, 0);
            leftPost.transform.localScale = new Vector3(0.12f, 1.4f, 0.12f);
            leftPost.GetComponent<Renderer>().material = woodMaterial;

            GameObject rightPost = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rightPost.transform.SetParent(boardObj.transform);
            rightPost.transform.localPosition = new Vector3(1.2f, 1.4f, 0);
            rightPost.transform.localScale = new Vector3(0.12f, 1.4f, 0.12f);
            rightPost.GetComponent<Renderer>().material = woodMaterial;

            // Whiteboard Panel
            GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "BoardPanel";
            panel.transform.SetParent(boardObj.transform);
            panel.transform.localPosition = new Vector3(0, 2.0f, 0);
            panel.transform.localScale = new Vector3(2.6f, 1.5f, 0.08f);
            panel.GetComponent<Renderer>().material = stoneFloorMaterial;

            // Attach SessionBoardController
            var boardScript = boardObj.AddComponent<SessionBoardController>();
        }

        private void CreateLighting(Transform parent)
        {
            GameObject lightObj = new GameObject("Sunlight_WarmCalm");
            lightObj.transform.SetParent(parent);
            Light sun = lightObj.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.95f, 0.88f); // Soft warm sunlight
            sun.intensity = 1.15f;
            sun.shadows = LightShadows.Soft;
            lightObj.transform.rotation = Quaternion.Euler(45f, 35f, 0);
        }
    }
}
