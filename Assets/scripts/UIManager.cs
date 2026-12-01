using System;
using TMPro;
using UnityEngine;

namespace DefaultNamespace
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private RectTransform menuTenda;
        
        private void Start()
        {
            coinsText.text = "0";
            GameManager.Instance.OnCoinsUpdate += UpdateCoins;
            EventBus.ObrirTenda += ObrirTenda;
        }

        private void OnDestroy()
        {
            GameManager.Instance.OnCoinsUpdate -= UpdateCoins;
            EventBus.ObrirTenda -= ObrirTenda;
        }

        private void UpdateCoins(int coins)
        {
            coinsText.text = coins.ToString();
        }

        private void ObrirTenda()
        {
            InputManager.UI.Enable();
            InputManager.Player.Disable();
            menuTenda.gameObject.SetActive(true);
        }

        public void Vendre()
        {
            menuTenda.gameObject.SetActive(false);
            EventBus.Vendre.Invoke();
            InputManager.Player.Enable();
            InputManager.UI.Disable();
        }
    }
}