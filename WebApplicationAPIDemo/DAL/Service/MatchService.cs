using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text.Json;
using WebApplicationAPIDemo.Model;
using WebApplicationAPIDemo.Persistence;

namespace WebApplicationAPIDemo.DAL.Service
{
    public class MatchService
    {
        // ==========================================
        // 1. GUARDAR / SOBRESCRIBIR PARTIDA
        // ==========================================
        public int SaveMatch(MatchRequest request)
        {
            using (var ctx = DbContext.GetInstance())
            {
                using (var transaction = ctx.BeginTransaction())
                {
                    try
                    {
                        int matchId = request.MatchId;

                        if (matchId == 0)
                        {
                            string queryMatch = @"INSERT INTO Matches 
                                (user_id, floor_reached, gold_collected, enemies_killed, play_time_seconds, is_finished) 
                                VALUES (@userId, @floor, @gold, @enemies, @time, @finished);
                                SELECT last_insert_rowid();";

                            using (var cmd = new SQLiteCommand(queryMatch, ctx))
                            {
                                cmd.Parameters.Add(new SQLiteParameter("@userId", request.UserId));
                                cmd.Parameters.Add(new SQLiteParameter("@floor", request.FloorReached));
                                cmd.Parameters.Add(new SQLiteParameter("@gold", request.GoldCollected));
                                cmd.Parameters.Add(new SQLiteParameter("@enemies", request.EnemiesKilled));
                                cmd.Parameters.Add(new SQLiteParameter("@time", request.PlayTimeSeconds));
                                cmd.Parameters.Add(new SQLiteParameter("@finished", request.IsFinished ? 1 : 0));

                                matchId = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                        }
                        else
                        {
                            string queryMatch = @"UPDATE Matches SET 
                                floor_reached = @floor, gold_collected = @gold, enemies_killed = @enemies, 
                                play_time_seconds = @time, is_finished = @finished, last_saved = CURRENT_TIMESTAMP
                                WHERE id = @mId AND user_id = @userId";

                            using (var cmd = new SQLiteCommand(queryMatch, ctx))
                            {
                                cmd.Parameters.Add(new SQLiteParameter("@mId", matchId));
                                cmd.Parameters.Add(new SQLiteParameter("@userId", request.UserId));
                                cmd.Parameters.Add(new SQLiteParameter("@floor", request.FloorReached));
                                cmd.Parameters.Add(new SQLiteParameter("@gold", request.GoldCollected));
                                cmd.Parameters.Add(new SQLiteParameter("@enemies", request.EnemiesKilled));
                                cmd.Parameters.Add(new SQLiteParameter("@time", request.PlayTimeSeconds));
                                cmd.Parameters.Add(new SQLiteParameter("@finished", request.IsFinished ? 1 : 0));
                                cmd.ExecuteNonQuery();
                            }

                            // Limpieza profunda de TODOS los elementos viejos
                            using (var cmd = new SQLiteCommand("DELETE FROM Match_Characters WHERE match_id = @mId", ctx)) { cmd.Parameters.Add(new SQLiteParameter("@mId", matchId)); cmd.ExecuteNonQuery(); }
                            using (var cmd = new SQLiteCommand("DELETE FROM Match_Cards WHERE match_id = @mId", ctx)) { cmd.Parameters.Add(new SQLiteParameter("@mId", matchId)); cmd.ExecuteNonQuery(); }
                            using (var cmd = new SQLiteCommand("DELETE FROM Match_Enemies WHERE match_id = @mId", ctx)) { cmd.Parameters.Add(new SQLiteParameter("@mId", matchId)); cmd.ExecuteNonQuery(); }
                            using (var cmd = new SQLiteCommand("DELETE FROM Match_GridCells WHERE match_id = @mId", ctx)) { cmd.Parameters.Add(new SQLiteParameter("@mId", matchId)); cmd.ExecuteNonQuery(); }
                        }

                        // C) INSERTAMOS LOS ALIADOS
                        foreach (var chara in request.Characters)
                        {
                            string queryChar = @"INSERT INTO Match_Characters 
                                (match_id, character_name, current_life, current_mana, max_life, max_mana, attack, defense, speed, crit_chance, evasion, active_effects) 
                                VALUES (@mId, @name, @life, @mana, @maxLife, @maxMana, @atk, @def, @spd, @crit, @eva, @eff)";
                            using (var cmd = new SQLiteCommand(queryChar, ctx))
                            {
                                cmd.Parameters.Add(new SQLiteParameter("@mId", matchId));
                                cmd.Parameters.Add(new SQLiteParameter("@name", chara.CharacterName));
                                cmd.Parameters.Add(new SQLiteParameter("@life", chara.CurrentLife));
                                cmd.Parameters.Add(new SQLiteParameter("@mana", chara.CurrentMana));
                                cmd.Parameters.Add(new SQLiteParameter("@maxLife", chara.MaxLife));
                                cmd.Parameters.Add(new SQLiteParameter("@maxMana", chara.MaxMana));
                                cmd.Parameters.Add(new SQLiteParameter("@atk", chara.Attack));
                                cmd.Parameters.Add(new SQLiteParameter("@def", chara.Defense));
                                cmd.Parameters.Add(new SQLiteParameter("@spd", chara.Speed));
                                cmd.Parameters.Add(new SQLiteParameter("@crit", chara.CritChance));
                                cmd.Parameters.Add(new SQLiteParameter("@eva", chara.Evasion));

                                // El truco mágico: Convertimos la lista de venenos/bufos en un string JSON
                                cmd.Parameters.Add(new SQLiteParameter("@eff", JsonSerializer.Serialize(chara.ActiveEffects)));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // D) INSERTAMOS LOS ENEMIGOS
                        foreach (var enemy in request.Enemies)
                        {
                            string queryEnemy = @"INSERT INTO Match_Enemies 
                                (match_id, enemy_id, grid_x, grid_y, current_life, max_life, max_mana, attack, defense, speed, crit_chance, evasion, active_effects) 
                                VALUES (@mId, @eId, @x, @y, @life, @maxLife, @maxMana, @atk, @def, @spd, @crit, @eva, @eff)";
                            using (var cmd = new SQLiteCommand(queryEnemy, ctx))
                            {
                                cmd.Parameters.Add(new SQLiteParameter("@mId", matchId));
                                cmd.Parameters.Add(new SQLiteParameter("@eId", enemy.EnemyID));
                                cmd.Parameters.Add(new SQLiteParameter("@x", enemy.GridX));
                                cmd.Parameters.Add(new SQLiteParameter("@y", enemy.GridY));
                                cmd.Parameters.Add(new SQLiteParameter("@life", enemy.CurrentLife));
                                cmd.Parameters.Add(new SQLiteParameter("@maxLife", enemy.MaxLife));
                                cmd.Parameters.Add(new SQLiteParameter("@maxMana", enemy.MaxMana));
                                cmd.Parameters.Add(new SQLiteParameter("@atk", enemy.Attack));
                                cmd.Parameters.Add(new SQLiteParameter("@def", enemy.Defense));
                                cmd.Parameters.Add(new SQLiteParameter("@spd", enemy.Speed));
                                cmd.Parameters.Add(new SQLiteParameter("@crit", enemy.CritChance));
                                cmd.Parameters.Add(new SQLiteParameter("@eva", enemy.Evasion));
                                cmd.Parameters.Add(new SQLiteParameter("@eff", JsonSerializer.Serialize(enemy.ActiveEffects)));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // E) INSERTAMOS LAS CASILLAS DEL TABLERO
                        foreach (var cell in request.GridCells)
                        {
                            string queryCell = "INSERT INTO Match_GridCells (match_id, grid_x, grid_y, effect_type) VALUES (@mId, @x, @y, @eff)";
                            using (var cmd = new SQLiteCommand(queryCell, ctx))
                            {
                                cmd.Parameters.Add(new SQLiteParameter("@mId", matchId));
                                cmd.Parameters.Add(new SQLiteParameter("@x", cell.X));
                                cmd.Parameters.Add(new SQLiteParameter("@y", cell.Y));
                                cmd.Parameters.Add(new SQLiteParameter("@eff", cell.Effect));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // F) INSERTAMOS LAS CARTAS (Sin cambios)
                        foreach (var cardId in request.PurchasedCardIds)
                        {
                            string queryCard = "INSERT INTO Match_Cards (match_id, card_id) VALUES (@mId, @cId)";
                            using (var cmd = new SQLiteCommand(queryCard, ctx))
                            {
                                cmd.Parameters.Add(new SQLiteParameter("@mId", matchId));
                                cmd.Parameters.Add(new SQLiteParameter("@cId", cardId));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return matchId;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Error al guardar la partida: " + ex.Message);
                    }
                }
            }
        }

        // ==========================================
        // 2. RECUPERAR PARTIDAS INCOMPLETAS (LOAD GAME)
        // ==========================================
        public List<MatchRequest> GetActiveMatches(int userId)
        {
            var activeMatches = new List<MatchRequest>();
            using (var ctx = DbContext.GetInstance())
            {
                string query = "SELECT * FROM Matches WHERE user_id = @uId AND is_finished = 0 ORDER BY last_saved DESC";
                using (var cmd = new SQLiteCommand(query, ctx))
                {
                    cmd.Parameters.Add(new SQLiteParameter("@uId", userId));
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var match = new MatchRequest
                            {
                                MatchId = Convert.ToInt32(reader["id"]),
                                UserId = userId,
                                FloorReached = Convert.ToInt32(reader["floor_reached"]),
                                GoldCollected = Convert.ToInt32(reader["gold_collected"]),
                                EnemiesKilled = Convert.ToInt32(reader["enemies_killed"]),
                                PlayTimeSeconds = Convert.ToInt32(reader["play_time_seconds"]),
                                IsFinished = false,
                                LastSaved = Convert.ToDateTime(reader["last_saved"])
                            };
                            activeMatches.Add(match);
                        }
                    }
                }

                foreach (var match in activeMatches)
                {
                    match.Characters = GetCharactersForMatch(match.MatchId, ctx);
                    match.Enemies = GetEnemiesForMatch(match.MatchId, ctx);
                    match.GridCells = GetGridCellsForMatch(match.MatchId, ctx);
                    match.PurchasedCardIds = GetCardsForMatch(match.MatchId, ctx);
                }
            }
            return activeMatches;
        }

        // ==========================================
        // 3. RECUPERAR HISTORIAL
        // ==========================================
        public List<MatchRequest> GetHistory(int userId)
        {
            var history = new List<MatchRequest>();
            using (var ctx = DbContext.GetInstance())
            {
                string query = "SELECT * FROM Matches WHERE user_id = @uId AND is_finished = 1 ORDER BY last_saved DESC";
                using (var cmd = new SQLiteCommand(query, ctx))
                {
                    cmd.Parameters.Add(new SQLiteParameter("@uId", userId));
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var match = new MatchRequest
                            {
                                MatchId = Convert.ToInt32(reader["id"]),
                                UserId = userId,
                                FloorReached = Convert.ToInt32(reader["floor_reached"]),
                                GoldCollected = Convert.ToInt32(reader["gold_collected"]),
                                EnemiesKilled = Convert.ToInt32(reader["enemies_killed"]),
                                PlayTimeSeconds = Convert.ToInt32(reader["play_time_seconds"]),
                                IsFinished = true,
                                LastSaved = Convert.ToDateTime(reader["last_saved"])
                            };
                            history.Add(match);
                        }
                    }
                }

                foreach (var match in history)
                {
                    match.Characters = GetCharactersForMatch(match.MatchId, ctx);
                    match.Enemies = GetEnemiesForMatch(match.MatchId, ctx);
                }
            }
            return history;
        }

        // ==========================================
        // MÉTODOS DE APOYO (Helpers)
        // ==========================================
        private List<SavedCharacter> GetCharactersForMatch(int matchId, SQLiteConnection ctx)
        {
            var chars = new List<SavedCharacter>();
            string query = "SELECT * FROM Match_Characters WHERE match_id = @mId";
            using (var cmd = new SQLiteCommand(query, ctx))
            {
                cmd.Parameters.Add(new SQLiteParameter("@mId", matchId));
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string jsonEffects = reader["active_effects"] != DBNull.Value ? reader["active_effects"].ToString() : "[]";

                        chars.Add(new SavedCharacter
                        {
                            CharacterName = reader["character_name"].ToString(),
                            CurrentLife = Convert.ToInt32(reader["current_life"]),
                            CurrentMana = Convert.ToInt32(reader["current_mana"]),
                            MaxLife = reader["max_life"] != DBNull.Value ? Convert.ToInt32(reader["max_life"]) : 0,
                            MaxMana = reader["max_mana"] != DBNull.Value ? Convert.ToInt32(reader["max_mana"]) : 0,
                            Attack = reader["attack"] != DBNull.Value ? Convert.ToInt32(reader["attack"]) : 0,
                            Defense = reader["defense"] != DBNull.Value ? Convert.ToSingle(reader["defense"]) : 0f,
                            Speed = reader["speed"] != DBNull.Value ? Convert.ToInt32(reader["speed"]) : 0,
                            CritChance = reader["crit_chance"] != DBNull.Value ? Convert.ToInt32(reader["crit_chance"]) : 0,
                            Evasion = reader["evasion"] != DBNull.Value ? Convert.ToInt32(reader["evasion"]) : 0,
                            ActiveEffects = JsonSerializer.Deserialize<List<SavedEffect>>(jsonEffects)
                        });
                    }
                }
            }
            return chars;
        }

        private List<EnemySaveData> GetEnemiesForMatch(int matchId, SQLiteConnection ctx)
        {
            var enemies = new List<EnemySaveData>();
            string query = "SELECT * FROM Match_Enemies WHERE match_id = @mId";
            using (var cmd = new SQLiteCommand(query, ctx))
            {
                cmd.Parameters.Add(new SQLiteParameter("@mId", matchId));
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string jsonEffects = reader["active_effects"] != DBNull.Value ? reader["active_effects"].ToString() : "[]";

                        enemies.Add(new EnemySaveData
                        {
                            EnemyID = reader["enemy_id"].ToString(),
                            GridX = Convert.ToInt32(reader["grid_x"]),
                            GridY = Convert.ToInt32(reader["grid_y"]),
                            CurrentLife = Convert.ToInt32(reader["current_life"]),
                            MaxLife = Convert.ToInt32(reader["max_life"]),
                            MaxMana = reader["max_mana"] != DBNull.Value ? Convert.ToInt32(reader["max_mana"]) : 0,
                            Attack = Convert.ToInt32(reader["attack"]),
                            Defense = Convert.ToSingle(reader["defense"]),
                            Speed = Convert.ToInt32(reader["speed"]),
                            CritChance = Convert.ToInt32(reader["crit_chance"]),
                            Evasion = Convert.ToInt32(reader["evasion"]),
                            ActiveEffects = JsonSerializer.Deserialize<List<SavedEffect>>(jsonEffects)
                        });
                    }
                }
            }
            return enemies;
        }

        private List<SavedGridCell> GetGridCellsForMatch(int matchId, SQLiteConnection ctx)
        {
            var cells = new List<SavedGridCell>();
            string query = "SELECT * FROM Match_GridCells WHERE match_id = @mId";
            using (var cmd = new SQLiteCommand(query, ctx))
            {
                cmd.Parameters.Add(new SQLiteParameter("@mId", matchId));
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cells.Add(new SavedGridCell
                        {
                            X = Convert.ToInt32(reader["grid_x"]),
                            Y = Convert.ToInt32(reader["grid_y"]),
                            Effect = Convert.ToInt32(reader["effect_type"])
                        });
                    }
                }
            }
            return cells;
        }

        private List<int> GetCardsForMatch(int matchId, SQLiteConnection ctx)
        {
            var cards = new List<int>();
            string query = "SELECT card_id FROM Match_Cards WHERE match_id = @mId";
            using (var cmd = new SQLiteCommand(query, ctx))
            {
                cmd.Parameters.Add(new SQLiteParameter("@mId", matchId));
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) cards.Add(Convert.ToInt32(reader["card_id"]));
                }
            }
            return cards;
        }
    }
}