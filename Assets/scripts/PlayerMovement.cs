using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using DefaultNamespace;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private const string _saveFile = "game.json";
    
    [SerializeField] private float speed;
    private Rigidbody2D _rigidbody;
    private Vector2 _moveDir;
    private List<PeixGroup> _inventari = new();

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        InputManager.Player.Enable();
        EventBus.Vendre += Vendre;
    }

    private void OnDestroy()
    {
        EventBus.Vendre -= Vendre;
    }

    private void Vendre()
    {
        int totalCoins = 0;
        if (_inventari.Count > 0)
        {
            EventBus.GenerarBancs.Invoke();    
        }
        
        foreach (PeixGroup peixos in _inventari)
        {
            totalCoins += peixos.peix.Preu * peixos.quantitat;
            print($"[VENTA] {peixos.peix.Nom} - {peixos.quantitat} - Total: {peixos.peix.Preu * peixos.quantitat} monedes");
        }
        
        print($"[VENTA] obtingudes {totalCoins} monedes");

        GameManager.Instance.Coins += totalCoins;
        
        _inventari.Clear();
    }

    void Update()
    {
        _moveDir = InputManager.Player.Moure.ReadValue<Vector2>().normalized;

        if (InputManager.Player.Accio.WasPressedThisFrame())
        {
            foreach (var hit in Physics2D.OverlapCircleAll(transform.position, 1f, LayerMask.GetMask("Interactable")))
            {
                if (hit.gameObject.TryGetComponent(out Banc banc))
                {
                    StartCoroutine(Pescar(banc));
                    return;
                }
                else if (hit.gameObject.CompareTag("Far"))
                {
                    EventBus.ObrirTenda.Invoke();
                    return;
                }
            }
        }

        if (InputManager.Player.Carregar.WasPressedThisFrame())
        {
            Load();
            EventBus.GenerarBancs.Invoke();
        }

        if (InputManager.Player.Desar.WasPressedThisFrame())
        {
            Save();
        }
    }

    private IEnumerator Pescar(Banc banc)
    {
        InputManager.Player.Disable();
        print("[PESCA] en procés");
        yield return new WaitForSeconds(0.5f);
        PeixGroup pesca = banc.Pescar();
        print($"[PESCA] obtingut {pesca.peix.Nom} - {pesca.quantitat}");
        foreach (PeixGroup ip in _inventari)
        {
            if (ip.peix == pesca.peix)
            {
                ip.quantitat += pesca.quantitat;
                InputManager.Player.Enable();
                yield break;
            }
        }
        _inventari.Add(pesca);
        InputManager.Player.Enable();
    }
 
    private void FixedUpdate()
    {
        _rigidbody.linearVelocity = _moveDir * speed;
    }
    
    public void Save()
    {
        string filepath = GetFilePath();
        
        try
        {
            SaveData saveData = new SaveData(GameManager.Instance.Coins, transform.position);
            File.WriteAllText(filepath, JsonUtility.ToJson(saveData, true));
            print($"Partida guardada ({saveData.coins} monedes i posició {saveData.position})");
        }
        catch (Exception e)
        {
            Debug.LogError($"Error: Could not save {filepath} : {e.Message}");
        }
    }

    public bool Load()
    {
        string filepath = GetFilePath();
        try
        {
            SaveData saveData;
            saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(filepath));
            GameManager.Instance.Coins = saveData.coins;
            transform.position = saveData.position;
            print($"Partida carregada ({saveData.coins} monedes i posició {saveData.position})");
            return true;
        }
        catch
        {
            Debug.Log("No hi ha cap partida guardada");
            return false;
        }
    }
    
    [Serializable]
    struct SaveData
    {
        public int coins;
        public Vector2 position;

        public SaveData(int coins, Vector2 position)
        {
            this.coins = coins;
            this.position = position;
        }
    }
        
    private string GetFilePath()
    {
#if UNITY_EDITOR
        return _saveFile;
#else
            return Path.Combine(Application.persistentDataPath, _saveFile);
#endif
    }
}
