using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Random = UnityEngine.Random;

namespace DefaultNamespace
{
    public class GameManager : MonoBehaviour
    {
        private static GameManager _instance;
        public static GameManager Instance => _instance;

        private List<Banc> _bancsGenerats = new();
        
        
        [SerializeField] private BancEntry[] bancs;
        [SerializeField] private Banc bancPrefab;
        [SerializeField] private Transform maxSpawnPoint;
        [SerializeField] private Transform minSpawnPoint;
        [SerializeField] private Light2D llumGlobal;
        private int _coins;

        public int Coins
        {
            get => _coins;
            set
            {
                _coins = value;
                OnCoinsUpdate?.Invoke(_coins);
            }
        }

        public event Action<int> OnCoinsUpdate;

        private void Awake()
        {
            if (_instance != null)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
        }

        private void Start()
        {
            GenerarBancs();
            EventBus.GenerarBancs += GenerarBancs;
            StartCoroutine(CicleDiaNit());
        }

        private IEnumerator CicleDiaNit()
        {
            while (true)
            {
                yield return new WaitForSeconds(15);
                float timer = 0f;
                while (timer < 1f)
                {
                    timer += Time.deltaTime;
                    float t = Mathf.Clamp01(timer / 1f);
                    llumGlobal.intensity = Mathf.Lerp(1f, 0.03f, t);
                    llumGlobal.intensity = 0.03f;
                    yield return null;
                }
                yield return new WaitForSeconds(15);
                timer = 0f;
                while (timer < 1f)
                {
                    timer += Time.deltaTime;
                    float t = Mathf.Clamp01(timer / 1f);
                    llumGlobal.intensity = Mathf.Lerp(0.03f, 1f, t);
                    llumGlobal.intensity = 1f;
                    yield return null;
                }
            }
        }

        private void OnDestroy()
        {
            EventBus.GenerarBancs -= GenerarBancs;
        }

        public void GenerarBancs()
        {
            foreach (Banc banc in _bancsGenerats)
            {
                Destroy(banc.gameObject);
            }
            
            _bancsGenerats.Clear();
            
            for (int i = 0; i < 5; i++)
            {
                GenerarBanc();
            }
        }

        public void GenerarBanc()
        {
            Vector2 posicio = new Vector2(
                Random.Range(minSpawnPoint.position.x, maxSpawnPoint.position.x),
                Random.Range(minSpawnPoint.position.y, maxSpawnPoint.position.y)
            );

            Banc newBanc = Instantiate(bancPrefab);
            newBanc.transform.position = posicio;
            PeixGroup peixos = GetRandomPeixos();
            newBanc.Init(peixos);
            
            print($"[SPAWN] {peixos.peix.Nom} - {peixos.quantitat} : {posicio}");
            _bancsGenerats.Add(newBanc);
            newBanc.OnPescar += OnPescar;
        }

        private void OnPescar(Banc banc)
        {
            banc.OnPescar -= OnPescar;
            _bancsGenerats.Remove(banc);
        }
        
        public PeixGroup GetRandomPeixos()
        {
            float totalChance = 0f;

            foreach (BancEntry e in bancs)
            {
                totalChance += e.probabilitat;
            }
            
            if (totalChance <= 0f) return new PeixGroup(bancs[0].peix, 
                Random.Range(bancs[0].quantitatMin,bancs[0].quantitatMax));

            float random = Random.Range(0f, totalChance);
            
            foreach (BancEntry e in bancs)
            {
                random -= e.probabilitat;
                
                if (random <= 0f) 
                    return new PeixGroup(e.peix, Random.Range(e.quantitatMin,e.quantitatMax));
            }
            
            return new PeixGroup(bancs[0].peix, 
                Random.Range(bancs[0].quantitatMin,bancs[0].quantitatMax));
        }
        
        

        [Serializable]
        struct BancEntry
        {
            public Peix peix;
            [UnityEngine.Range(0f, 100f)] public float probabilitat;
            public int quantitatMin;
            public int quantitatMax;
        }
    }
}