using UnityEngine;

namespace DefaultNamespace
{
    [CreateAssetMenu(fileName = "Peix", menuName = "Peix", order = 0)]
    public class Peix : ScriptableObject
    {
        [SerializeField] private string _nom;
        public string Nom => _nom;
        [SerializeField] private int _preu;
        public int Preu => _preu;
    }
}