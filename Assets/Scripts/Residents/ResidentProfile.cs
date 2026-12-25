// Written with Claude; edited by Ahmet: resident character data
using UnityEngine;

namespace UnfitExpress.Residents
{
    /// <summary>Who a resident is. Everything here is told to the model, so edit it to change the character.</summary>
    [CreateAssetMenu(menuName = "Unfit Express/Resident")]
    public sealed class ResidentProfile : ScriptableObject
    {
        [SerializeField] private string fullName;
        [SerializeField] private string shortName;
        [SerializeField] private string role;
        [SerializeField, TextArea(3, 8)] private string life;
        [SerializeField, TextArea(3, 8)] private string beliefs;
        [SerializeField, TextArea(3, 8)] private string personality;
        [SerializeField, TextArea(2, 6)] private string wayOfTalking;
        [Tooltip("A few lines of small talk. These shape how the resident sounds more than anything else here.")]
        [SerializeField, TextArea(4, 12)] private string examples;
        [SerializeField, TextArea(2, 6)] private string parcel;
        [SerializeField, TextArea(2, 6)] private string neighbours;

        [Header("Said when the AI is not available")]
        [SerializeField, TextArea(1, 3)] private string thanks;
        [SerializeField, TextArea(1, 3)] private string thanksForDamaged;
        [SerializeField, TextArea(1, 3)] private string hello;

        public string FullName => fullName;
        public string ShortName => shortName;
        public string Role => role;
        public string Life => life;
        public string Beliefs => beliefs;
        public string Personality => personality;
        public string WayOfTalking => wayOfTalking;
        public string Examples => examples;
        public string Parcel => parcel;
        public string Neighbours => neighbours;
        public string Thanks => thanks;
        public string ThanksForDamaged => thanksForDamaged;
        public string Hello => hello;
    }
}
