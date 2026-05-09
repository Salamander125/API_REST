using System;
using System.Collections.Generic;

namespace WebApplicationAPIDemo.Model
{
    // Efectos Alterados
    public class SavedEffect
    {
        public int Type { get; set; } // Lo leemos como int desde el Enum de Unity
        public int Duration { get; set; }
        public int Intensity { get; set; }
    }

    public class SavedCharacter
    {
        public string CharacterName { get; set; }
        public int CurrentLife { get; set; }
        public int CurrentMana { get; set; }
        public int MaxLife { get; set; }
        public int MaxMana { get; set; }
        public int Attack { get; set; }
        public float Defense { get; set; }
        public int Speed { get; set; }
        public int CritChance { get; set; }
        public int Evasion { get; set; }
        public List<SavedEffect> ActiveEffects { get; set; } = new List<SavedEffect>();
    }

    public class EnemySaveData
    {
        public string EnemyID { get; set; }
        public int GridX { get; set; }
        public int GridY { get; set; }
        public int CurrentLife { get; set; }
        public int CurrentMana { get; set; }
        public int MaxLife { get; set; }
        public int MaxMana { get; set; }
        public int Attack { get; set; }
        public float Defense { get; set; }
        public int Speed { get; set; }
        public int CritChance { get; set; }
        public int Evasion { get; set; }
        public List<SavedEffect> ActiveEffects { get; set; } = new List<SavedEffect>();
    }

    public class SavedGridCell
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Effect { get; set; } // Enum de efecto
    }

    public class MatchRequest
    {
        public int MatchId { get; set; }
        public int UserId { get; set; }
        public int FloorReached { get; set; }
        public int GoldCollected { get; set; }
        public int EnemiesKilled { get; set; }
        public int PlayTimeSeconds { get; set; }
        public bool IsFinished { get; set; }
        public DateTime LastSaved { get; set; }

        public List<SavedCharacter> Characters { get; set; } = new List<SavedCharacter>();
        public List<EnemySaveData> Enemies { get; set; } = new List<EnemySaveData>();
        public List<SavedGridCell> GridCells { get; set; } = new List<SavedGridCell>();
        public List<int> PurchasedCardIds { get; set; } = new List<int>();
    }
}