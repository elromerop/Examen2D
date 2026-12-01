using System;
using UnityEngine;

namespace DefaultNamespace
{
    public class Banc : MonoBehaviour
    {
        private Peix _peix;
        private int _quantitat;
        public event Action<Banc> OnPescar;

        public void Init(PeixGroup peixos)
        {
            _peix = peixos.peix;
            _quantitat = peixos.quantitat;
        }

        public PeixGroup Pescar()
        {
            OnPescar?.Invoke(this);
            Destroy(gameObject);
            return new PeixGroup(_peix, _quantitat);
        }
    }
}