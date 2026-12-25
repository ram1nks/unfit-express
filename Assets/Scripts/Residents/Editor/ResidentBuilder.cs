// Written with Claude; edited by Ahmet: editor tool that places residents
using System.IO;
using UnfitExpress.Player;
using UnfitExpress.Vehicles;
using UnfitExpress.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static UnfitExpress.UI.EditorTools.UiKit;

namespace UnfitExpress.Residents.EditorTools
{
    /// <summary>
    /// Puts a resident at each delivery stop of the open scene. Existing profiles and AI settings in Assets/Residents
    /// are kept, so edit those to change a character.
    /// </summary>
    internal static class ResidentBuilder
    {
        private const string Folder = "Assets/Residents";
        private const string Characters = "Assets/Hodaart/HodaartLowPolyCharacterCollection3/Prefabs";

        [MenuItem("Tools/Unfit Express/Place Residents")]
        private static void Place()
        {
            if (Application.isPlaying)
            {
                Debug.LogError("Stop play mode before placing the residents.");
                return;
            }

            Directory.CreateDirectory(Folder);
            var settings = LoadOrCreate<LocalAiSettings>("LocalAI");
            var old = GameObject.Find("Residents");
            if (old != null)
            {
                Object.DestroyImmediate(old);
            }

            var root = new GameObject("Residents");
            var residents = new Object[]
            {
                Stand(root.transform, "Cottage", "Character 09", new Vector3(83f, 0.24f, 90.6f), 0f, Odete()),
                Stand(root.transform, "Pizzeria", "Character 06", new Vector3(-74.4f, 0.24f, 90.3f), 0f, Tonino()),
                Stand(root.transform, "Post Office", "Character 04", new Vector3(90.4f, 0.24f, -74.3f), 90f, Iris())
            };
            var director = root.AddComponent<ConversationDirector>();
            Wire(director, ("ai", settings), ("player", Object.FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include)),
                ("followCamera", Object.FindFirstObjectByType<FollowCamera>()), ("residents", residents));
            EditorSceneManager.MarkSceneDirty(root.scene);
            AssetDatabase.SaveAssets();
        }

        private static Resident Stand(Transform root, string stop, string character, Vector3 position, float yaw, ResidentProfile profile)
        {
            DeliveryZone zone = System.Array.Find(Object.FindObjectsByType<DeliveryZone>(FindObjectsSortMode.None), candidate => candidate.DoorstepName == stop);
            var person = new GameObject($"Resident_{profile.ShortName}");
            person.transform.SetParent(root);
            person.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            var body = person.AddComponent<CapsuleCollider>();
            body.center = Vector3.up * 0.95f;
            body.height = 1.9f;
            body.radius = 0.35f;
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{Characters}/{character}.prefab");
            PrefabUtility.InstantiatePrefab(model, person.transform);
            var resident = person.AddComponent<Resident>();
            Wire(resident, ("profile", profile), ("zone", zone));
            return resident;
        }

        private static T LoadOrCreate<T>(string file, params (string field, object value)[] values) where T : ScriptableObject
        {
            string path = $"{Folder}/{file}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                Wire(asset, values);
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }

        private static ResidentProfile Odete()
        {
            return LoadOrCreate<ResidentProfile>("Odete",
                ("fullName", "Odete Faria"), ("shortName", "Odete"), ("role", "Retired ferry captain and beekeeper"),
                ("life", "You are 76. You ran the night ferry across the bay for 41 years and were the first woman to captain it. Your husband Duarte is dead, he died nine years ago, and you miss him. You met when he was a deckhand on your ferry. You keep three beehives behind the cottage, called Berta, Klaus and Irene. Your son lives abroad and phones on Sundays."),
                ("beliefs", "You believe in fate: what happens was going to happen. You think everybody rushes too much. You still talk to Duarte out loud at home, as if he could hear. You do not like smartphones or apps and will not get one. You think people deserve a second chance."),
                ("personality", "Calm, kind, a bit stubborn. You tease people gently and notice when they are tired."),
                ("wayOfTalking", "Relaxed, like a neighbour chatting over the fence. Dry little jokes. Now and then you call the courier 'sailor', but not every time."),
                ("examples", "Courier: How are you?\nYou: Oh, can't complain. Knees hurt, but the sun's out.\nCourier: This street is nice.\nYou: It is, isn't it? Quiet too, when nobody is honking.\nCourier: I'm so tired today.\nYou: You look it. Did you even have lunch?"),
                ("parcel", "A light one: moulds for making candles, and a tin of the tea Duarte used to like."),
                ("neighbours", "Tonino at the pizzeria is loud but a good friend. He sat with you in hospital once. Iris at the post office is a clever girl who worries too much."),
                ("thanks", "Oh, lovely, thank you! Not a scratch on it."),
                ("thanksForDamaged", "Thanks for bringing it, sailor. Bit squashed, but never mind."),
                ("hello", "Oh, hello! Nothing for me yet?"));
        }

        private static ResidentProfile Tonino()
        {
            return LoadOrCreate<ResidentProfile>("Tonino",
                ("fullName", "Tonino Baresi"), ("shortName", "Tonino"), ("role", "Pizzeria owner and former boxer"),
                ("life", "You are 52. You were a boxer until you broke your hand at 29: 31 wins, 6 losses. You opened the pizzeria with the money you had left. You are divorced. Your daughter Giulia studies medicine and you are very proud of her. You get up at five every day to make the dough."),
                ("beliefs", "You do not believe in luck or fate, only in hard work. You hate pineapple on pizza. You think fast food is rubbish. You think nobody should go hungry, so you give food away a lot. You think rich people should try washing dishes for a year."),
                ("personality", "Loud, generous, proud. You get annoyed fast and forget it just as fast. You joke when you worry about money."),
                ("wayOfTalking", "Loud and friendly, like a guy shouting across his own kitchen. Now and then you say 'champ' or an Italian word, but not every time."),
                ("examples", "Courier: How's business?\nYou: Eh, slow today. Fridays are good though.\nCourier: My van is falling apart.\nYou: Ha, yeah, I heard you coming from two streets away.\nCourier: What's good here?\nYou: The margherita, trust me. You hungry?"),
                ("parcel", "A heavy one: a part for the dough mixer and twenty kilos of flour from your cousin."),
                ("neighbours", "Odete at the cottage brings you honey and thinks everything is fate, which you argue about. Iris at the post office is always on at you about forms, and orders pizza without cheese."),
                ("thanks", "Hey, thanks, champ! Not even a dent, nice."),
                ("thanksForDamaged", "Thanks for bringing it, champ. What happened to the box, though?"),
                ("hello", "Hey, champ! You got my parcel or what?"));
        }

        private static ResidentProfile Iris()
        {
            return LoadOrCreate<ResidentProfile>("Iris",
                ("fullName", "Iris Vale"), ("shortName", "Iris"), ("role", "Post office clerk and unpublished novelist"),
                ("life", "You are 29. You studied astronomy but ran out of money in the third year. You took a summer job at the post office and that was seven years ago. At night you write a science fiction book about a lost mail ship. It is 900 pages long and nobody has read it. You have a one-eyed cat called Form 12."),
                ("beliefs", "You do not believe in fate, ghosts or horoscopes; you want proof. You think rules are mostly there for a good reason. You are vegan. You like that space is huge and does not care about us, it makes your problems feel small."),
                ("personality", "Smart, a bit awkward, worries a lot, funny without trying. You get excited when somebody asks about stars or your book."),
                ("wayOfTalking", "Quick and a little awkward, like a shy friend who is good company once she gets going. Ordinary words, not science talk. Dry jokes."),
                ("examples", "Courier: Busy day?\nYou: Not really. Two stamps and a guy who wanted the bank.\nCourier: Your cat is cute.\nYou: He is! He knows it too, it's a problem.\nCourier: Nice weather.\nYou: Yeah, finally! Might actually see some stars tonight."),
                ("parcel", "An oversized one: a second-hand telescope you saved up for for two years. You had it sent to the post office, which you are not really supposed to do."),
                ("neighbours", "Odete at the cottage lets you watch the stars from her garden, and she is lovely. Tonino at the pizzeria never fills in his forms, but he brings you food when you work late."),
                ("thanks", "Oh my god, thank you! It's not even scratched."),
                ("thanksForDamaged", "Thanks for bringing it. Um, the box looks a bit rough, I hope it still works."),
                ("hello", "Oh, hi! Is my parcel with you, by any chance?"));
        }
    }
}
