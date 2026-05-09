using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplicationAPIDemo.Model
{
    public class AbilityModel
    {
        public int Id { get; set; }

        // NOMBRES EXACTOS a los de Unity para que el JsonUtility los empareje solos
        public string ownerCharacter { get; set; }
        public string nombre { get; set; }
        public int damage { get; set; }
        public int manaCost { get; set; }
        public int healAmount { get; set; }
        public bool targetsAllies { get; set; }

        // Los Enums de Unity los mandamos como string (Ej: "Cross", "Single").
        public string shape { get; set; }
        public int range { get; set; }

        public bool aplicaEstado { get; set; }
        public string tipoEstado { get; set; }
        public int duracionEstado { get; set; }
        public int potenciaEstado { get; set; }

        // Mapeo de vectores de Unity
        public Vector2IntDTO moveOffset { get; set; }
        public Vector3DTO spawnOffset { get; set; }

        // El ticket del guardarropa
        public string prefabPath { get; set; }

        public bool prefabPorCasilla { get; set; }
        public bool secuencial { get; set; }
        public float delayEntreCasillas { get; set; }
        public bool esUnitarget { get; set; }

        public string tipoMovimiento { get; set; }

        public string descripcion { get; set; }
    }

    // --- CLASES AUXILIARES PARA ENGAÑAR A UNITY ---
    // Cuando la API convierta esto a JSON, se verá así: "moveOffset": {"x": 0, "y": 1}
    // ¡Que es exactamente lo que Unity necesita para crear un Vector2Int!

    public class Vector2IntDTO
    {
        public int x { get; set; }
        public int y { get; set; }
    }

    public class Vector3DTO
    {
        public float x { get; set; }
        public float y { get; set; }
        public float z { get; set; }
    }
}
