using System;
using System.Collections.Generic;
using System.Data.SQLite;
using WebApplicationAPIDemo.Model;
using WebApplicationAPIDemo.Persistence;

namespace WebApplicationAPIDemo.DAL.Service
{
    public class CardService
    {
        public List<CardModel> GetAll()
        {
            var result = new List<CardModel>();

            using (var ctx = DbContext.GetInstance())
            {
                var query = "SELECT * FROM Cards";

                using (var command = new SQLiteCommand(query, ctx))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(MapReaderToCard(reader));
                        }
                    }
                }
            }
            return result;
        }

        public CardModel GetById(int Id)
        {
            CardModel card = null;

            using (var ctx = DbContext.GetInstance())
            {
                var query = "SELECT * FROM Cards WHERE id = @Id";
                using (var command = new SQLiteCommand(query, ctx))
                {
                    command.Parameters.Add(new SQLiteParameter("@Id", Id));
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            card = MapReaderToCard(reader);
                        }
                    }
                }
            }
            return card;
        }

        private CardModel MapReaderToCard(SQLiteDataReader reader)
        {
            return new CardModel
            {
                Id = Convert.ToInt32(reader["id"]),
                rarity = Convert.ToInt32(reader["rarity"]),
                description = reader["description"].ToString(),
                buffType = Convert.ToInt32(reader["buff_type"]),
                amount = Convert.ToSingle(reader["amount"]),

                // SQLite guarda bools como 1 y 0
                appliesState = Convert.ToInt32(reader["applies_state"]) == 1,

                stateToApply = Convert.ToInt32(reader["state_to_apply"]),
                stateDuration = Convert.ToInt32(reader["state_duration"]),
                stateIntensity = Convert.ToInt32(reader["state_intensity"])
            };
        }

        public CardModel Add(CardModel card)
        {
            using (var ctx = DbContext.GetInstance())
            {
                string query = @"INSERT INTO Cards 
                    (rarity, description, buff_type, amount, applies_state, state_to_apply, state_duration, state_intensity) 
                    VALUES 
                    (@rarity, @desc, @buffType, @amount, @appliesState, @stateToApply, @stateDuration, @stateIntensity)";

                using (var command = new SQLiteCommand(query, ctx))
                {
                    command.Parameters.Add(new SQLiteParameter("@rarity", card.rarity));
                    command.Parameters.Add(new SQLiteParameter("@desc", card.description));
                    command.Parameters.Add(new SQLiteParameter("@buffType", card.buffType));
                    command.Parameters.Add(new SQLiteParameter("@amount", card.amount));
                    command.Parameters.Add(new SQLiteParameter("@appliesState", card.appliesState ? 1 : 0));
                    command.Parameters.Add(new SQLiteParameter("@stateToApply", card.stateToApply));
                    command.Parameters.Add(new SQLiteParameter("@stateDuration", card.stateDuration));
                    command.Parameters.Add(new SQLiteParameter("@stateIntensity", card.stateIntensity));

                    command.ExecuteNonQuery();
                    command.CommandText = "SELECT last_insert_rowid()";
                    card.Id = Convert.ToInt32(command.ExecuteScalar());
                }
            }
            return card;
        }

        public bool Update(CardModel card)
        {
            int rows_affected = 0;
            using (var ctx = DbContext.GetInstance())
            {
                string query = @"UPDATE Cards SET 
                    rarity = @rarity, description = @desc, buff_type = @buffType, amount = @amount, 
                    applies_state = @appliesState, state_to_apply = @stateToApply, state_duration = @stateDuration, state_intensity = @stateIntensity 
                    WHERE id = @Id";

                using (var command = new SQLiteCommand(query, ctx))
                {
                    command.Parameters.Add(new SQLiteParameter("@Id", card.Id));
                    command.Parameters.Add(new SQLiteParameter("@rarity", card.rarity));
                    command.Parameters.Add(new SQLiteParameter("@desc", card.description));
                    command.Parameters.Add(new SQLiteParameter("@buffType", card.buffType));
                    command.Parameters.Add(new SQLiteParameter("@amount", card.amount));
                    command.Parameters.Add(new SQLiteParameter("@appliesState", card.appliesState ? 1 : 0));
                    command.Parameters.Add(new SQLiteParameter("@stateToApply", card.stateToApply));
                    command.Parameters.Add(new SQLiteParameter("@stateDuration", card.stateDuration));
                    command.Parameters.Add(new SQLiteParameter("@stateIntensity", card.stateIntensity));

                    rows_affected = command.ExecuteNonQuery();
                }
            }
            return rows_affected > 0;
        }

        public int Delete(int Id)
        {
            int rows_affected = 0;
            using (var ctx = DbContext.GetInstance())
            {
                string query = "DELETE FROM Cards WHERE id = @Id";
                using (var command = new SQLiteCommand(query, ctx))
                {
                    command.Parameters.Add(new SQLiteParameter("@Id", Id));
                    rows_affected = command.ExecuteNonQuery();
                }
            }
            return rows_affected;
        }
    }
}