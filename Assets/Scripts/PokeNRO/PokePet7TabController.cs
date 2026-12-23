using UnityEngine;

namespace PokeNRO.UI
{
    public enum PetTab
    {
        Attribute = 0,
        Friendship = 1,
        Skill = 2,
        Equip = 3,
        Train = 4,
        Evolve = 5,
        Gene = 6
    }

    /// <summary>
    /// Controller for the 7-tab Poke Dai Chien Pet UI (Sci-Fi cyan-gold theme).
    /// Hook each tab panel GameObject in the Inspector; clean mutual-exclusive switching.
    /// </summary>
    public class PokePet7TabController : MonoBehaviour
    {
        [Header("Assign 7 tab panel roots in order: Attribute..Gene")]
        public GameObject[] tabPanels = new GameObject[7];
        public PetTab ActiveTab { get; private set; } = PetTab.Attribute;

        private void OnEnable()
        {
            ShowTab((int)ActiveTab);
        }

        public void ShowTab(int index)
        {
            if (index < 0 || index >= 7) return;
            ActiveTab = (PetTab)index;
            for (int i = 0; i < tabPanels.Length; i++)
            {
                if (tabPanels[i] != null)
                    tabPanels[i].SetActive(i == index);
            }
        }
    }
}
