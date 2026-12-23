using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using Unity.Netcode;
using Unity.Netcode.Components;
using ARISECare.Core;
using ARISECare.Networking;
using ARISECare.NPC;
using ARISECare.Interaction;
using ARISECare.Desktop;
using ARISECare.XR;
using ARISECare.Procedural;
using System.IO;

namespace ARISECare.Editor
{
    public static class ArisePrefabSceneGenerator
    {
        private const string PrefabBasePath = "Assets/ARISECare/Prefabs/";
        private const string SceneBasePath = "Assets/ARISECare/Scenes/";

        [MenuItem("ARISE Care/Generate All Prefabs and Scenes")]
        public static void GenerateAll()
        {
            EnsureDirectories();
            GeneratePrefabs();
            GenerateScenes();
            ConfigureBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ARISE Care] All Prefabs and Scenes generated successfully.");
        }

        private static void EnsureDirectories()
        {
            string[] dirs = new string[]
            {
                "Assets/ARISECare/Prefabs/Players",
                "Assets/ARISECare/Prefabs/NPCs",
                "Assets/ARISECare/Prefabs/Environment",
                "Assets/ARISECare/Prefabs/UI",
                "Assets/ARISECare/Scenes"
            };
            foreach (var d in dirs)
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
        }

        private static void GeneratePrefabs()
        {
            // 1. NetworkPlayer Prefab
            GenerateNetworkPlayerPrefab(isFacilitator: false);

            // 2. FacilitatorAvatar Prefab
            GenerateNetworkPlayerPrefab(isFacilitator: true);

            // 3. WellbeingNPC Prefab
            GenerateNPCPrefab();

            // 4. TherapyChair Prefab
            GenerateTherapyChairPrefab();

            // 5. InteractiveMoodCard Prefab
            GenerateMoodCardPrefab();

            // 6. BreathingOrb Prefab
            GenerateBreathingOrbPrefab();

            // 7. SessionBoard Prefab
            GenerateSessionBoardPrefab();
        }

        private static void GenerateNetworkPlayerPrefab(bool isFacilitator)
        {
            string prefabName = isFacilitator ? "FacilitatorAvatar" : "NetworkPlayer";
            string path = $"{PrefabBasePath}Players/{prefabName}.prefab";

            GameObject root = new GameObject(prefabName);
            root.tag = "Player";

            // Netcode components
            root.AddComponent<NetworkObject>();
            root.AddComponent<NetworkTransform>();
            var netPlayer = root.AddComponent<NetworkPlayerController>();

            // Character Controller & Desktop Movement
            var cc = root.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0, 0.9f, 0);
            root.AddComponent<DesktopPlayerController>();
            root.AddComponent<XRInputHandler>();

            // Body Visual (Capsule)
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "BodyVisual";
            body.transform.SetParent(root.transform);
            body.transform.localPosition = new Vector3(0, 0.9f, 0);
            body.transform.localScale = new Vector3(0.6f, 0.9f, 0.6f);
            Object.DestroyImmediate(body.GetComponent<Collider>());

            // Head Visual (Sphere)
            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "HeadVisual";
            head.transform.SetParent(root.transform);
            head.transform.localPosition = new Vector3(0, 1.6f, 0);
            head.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
            Object.DestroyImmediate(head.GetComponent<Collider>());

            // Local Camera Rig
            GameObject camRig = new GameObject("LocalCameraRig");
            camRig.transform.SetParent(root.transform);
            camRig.transform.localPosition = new Vector3(0, 1.6f, 0);
            var cam = camRig.AddComponent<Camera>();
            cam.nearClipPlane = 0.1f;
            camRig.AddComponent<AudioListener>();

            // Save Prefab
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        private static void GenerateNPCPrefab()
        {
            string path = $"{PrefabBasePath}NPCs/WellbeingNPC.prefab";
            GameObject npc = new GameObject("WellbeingNPC");

            // Visual
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "NPC_Visual";
            body.transform.SetParent(npc.transform);
            body.transform.localPosition = new Vector3(0, 0.9f, 0);
            body.transform.localScale = new Vector3(0.55f, 0.9f, 0.55f);

            var col = npc.AddComponent<CapsuleCollider>();
            col.height = 1.8f;
            col.radius = 0.35f;
            col.center = new Vector3(0, 0.9f, 0);

            npc.AddComponent<WelcomeGuideNPC>();

            PrefabUtility.SaveAsPrefabAsset(npc, path);
            Object.DestroyImmediate(npc);
        }

        private static void GenerateTherapyChairPrefab()
        {
            string path = $"{PrefabBasePath}Environment/TherapyChair.prefab";
            GameObject chair = new GameObject("TherapyChair");

            GameObject cushion = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cushion.name = "Cushion";
            cushion.transform.SetParent(chair.transform);
            cushion.transform.localPosition = new Vector3(0, 0.35f, 0);
            cushion.transform.localScale = new Vector3(0.7f, 0.15f, 0.65f);

            GameObject backrest = GameObject.CreatePrimitive(PrimitiveType.Cube);
            backrest.name = "Backrest";
            backrest.transform.SetParent(chair.transform);
            backrest.transform.localPosition = new Vector3(0, 0.7f, -0.3f);
            backrest.transform.localScale = new Vector3(0.68f, 0.55f, 0.1f);

            chair.AddComponent<TherapyChairInteractable>();
            var col = chair.AddComponent<BoxCollider>();
            col.center = new Vector3(0, 0.5f, 0);
            col.size = new Vector3(0.8f, 1.0f, 0.8f);

            PrefabUtility.SaveAsPrefabAsset(chair, path);
            Object.DestroyImmediate(chair);
        }

        private static void GenerateMoodCardPrefab()
        {
            string path = $"{PrefabBasePath}Environment/InteractiveMoodCard.prefab";
            GameObject card = GameObject.CreatePrimitive(PrimitiveType.Cube);
            card.name = "InteractiveMoodCard";
            card.transform.localScale = new Vector3(0.4f, 0.05f, 0.55f);
            card.AddComponent<InteractiveMoodCard>();

            PrefabUtility.SaveAsPrefabAsset(card, path);
            Object.DestroyImmediate(card);
        }

        private static void GenerateBreathingOrbPrefab()
        {
            string path = $"{PrefabBasePath}Environment/BreathingOrb.prefab";
            GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            orb.name = "BreathingOrb";
            orb.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
            orb.AddComponent<BreathingOrbController>();

            PrefabUtility.SaveAsPrefabAsset(orb, path);
            Object.DestroyImmediate(orb);
        }

        private static void GenerateSessionBoardPrefab()
        {
            string path = $"{PrefabBasePath}Environment/SessionBoard.prefab";
            GameObject board = new GameObject("SessionBoard");

            GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "Panel";
            panel.transform.SetParent(board.transform);
            panel.transform.localPosition = new Vector3(0, 2f, 0);
            panel.transform.localScale = new Vector3(2.6f, 1.5f, 0.08f);

            board.AddComponent<SessionBoardController>();

            PrefabUtility.SaveAsPrefabAsset(board, path);
            Object.DestroyImmediate(board);
        }

        private static void GenerateScenes()
        {
            // 1. Bootstrap Scene
            CreateBootstrapScene();

            // 2. WelcomeLobby Scene
            CreateWelcomeLobbyScene();

            // 3. VirtualCalmRoom Scene
            CreateVirtualCalmRoomScene();

            // 4. PeerSupportGarden Scene
            CreatePeerSupportGardenScene();
        }

        private static void CreateBootstrapScene()
        {
            var scene = EditorSceneManager.NewScene(NewSetup.EmptyScene, NewSceneMode.Single);
            
            GameObject gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();

            GameObject safety = new GameObject("SafetyManager");
            safety.AddComponent<SafetyManager>();

            GameObject netMgr = new GameObject("NetworkManager");
            netMgr.AddComponent<NetworkManager>();
            netMgr.AddComponent<AriseNetworkManager>();

            GameObject webBridge = new GameObject("WebBridge");
            webBridge.AddComponent<WebBridge.UnityWebGLBridge>();

            EditorSceneManager.SaveScene(scene, $"{SceneBasePath}Bootstrap.unity");
        }

        private static void CreateWelcomeLobbyScene()
        {
            var scene = EditorSceneManager.NewScene(NewSetup.DefaultGameObjects, NewSceneMode.Single);
            
            // Environment floor
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            floor.name = "LobbyFloor";
            floor.transform.position = new Vector3(0, -0.1f, 0);
            floor.transform.localScale = new Vector3(20, 0.2f, 20);

            // Welcome Guide NPC
            GameObject npc = new GameObject("Guide_Aria");
            npc.transform.position = new Vector3(0, 0, 3f);
            npc.AddComponent<WelcomeGuideNPC>();

            EditorSceneManager.SaveScene(scene, $"{SceneBasePath}WelcomeLobby.unity");
        }

        private static void CreateVirtualCalmRoomScene()
        {
            var scene = EditorSceneManager.NewScene(NewSetup.DefaultGameObjects, NewSceneMode.Single);

            // Procedural Environment Builder generates the entire Calm Room
            GameObject builder = new GameObject("ProceduralEnvironmentBuilder");
            builder.AddComponent<ProceduralEnvironmentBuilder>();

            // Network Room State
            GameObject roomState = new GameObject("NetworkRoomState");
            roomState.AddComponent<NetworkObject>();
            roomState.AddComponent<NetworkRoomState>();

            // Facilitator Bot
            GameObject drElena = new GameObject("NPC_DrElena");
            drElena.transform.position = new Vector3(0, 0, 4.2f);
            drElena.AddComponent<ActivityFacilitatorNPC>();

            // Peer Participant Bot
            GameObject alex = new GameObject("NPC_Alex");
            alex.transform.position = new Vector3(2.8f, 0, 1.5f);
            alex.AddComponent<PeerParticipantNPC>();

            EditorSceneManager.SaveScene(scene, $"{SceneBasePath}VirtualCalmRoom.unity");
        }

        private static void CreatePeerSupportGardenScene()
        {
            var scene = EditorSceneManager.NewScene(NewSetup.DefaultGameObjects, NewSceneMode.Single);

            GameObject builder = new GameObject("ProceduralEnvironmentBuilder");
            builder.AddComponent<ProceduralEnvironmentBuilder>();

            // Milo Mindfulness Companion
            GameObject milo = new GameObject("NPC_Milo");
            milo.transform.position = new Vector3(5f, 0, 1f);
            milo.AddComponent<WellbeingCompanionNPC>();

            EditorSceneManager.SaveScene(scene, $"{SceneBasePath}PeerSupportGarden.unity");
        }

        private static void ConfigureBuildSettings()
        {
            EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[]
            {
                new EditorBuildSettingsScene($"{SceneBasePath}Bootstrap.unity", true),
                new EditorBuildSettingsScene($"{SceneBasePath}WelcomeLobby.unity", true),
                new EditorBuildSettingsScene($"{SceneBasePath}VirtualCalmRoom.unity", true),
                new EditorBuildSettingsScene($"{SceneBasePath}PeerSupportGarden.unity", true)
            };
            EditorBuildSettings.scenes = scenes;
        }
    }
}
