using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplicationAPIDemo.Model
{
    [Serializable]
    public class CardModel
    {
        public int Id { get; set; }

        // 0=Normal, 1=Especial, 2=Epica, 3=Mitica
        public int rarity { get; set; }
        public string description { get; set; }

        // 0=MaxLife, 1=MaxMana, 2=Attack, etc...
        public int buffType { get; set; }
        public float amount { get; set; }
        public bool appliesState { get; set; }

        // El ID numérico de tu StateType en Unity
        public int stateToApply { get; set; }
        public int stateDuration { get; set; }
        public int stateIntensity { get; set; }
    }
}
