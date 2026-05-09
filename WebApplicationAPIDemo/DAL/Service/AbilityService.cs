using System;
using System.Collections.Generic;
using System.Data.SQLite;
using WebApplicationAPIDemo.Model;
using WebApplicationAPIDemo.Persistence;

namespace WebApplicationAPIDemo.DAL.Service
{
    public class AbilityService
    {
        /// <summary>
        /// Obtiene TODAS las habilidades de la base de datos
        /// </summary>
        public List<AbilityModel> GetAll()
        {
            var result = new List<AbilityModel>();

            using (var ctx = DbContext.GetInstance())
            {
                var query = "SELECT * FROM Abilities";

                using (var command = new SQLiteCommand(query, ctx))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(MapReaderToAbility(reader));
                        }
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// NUEVO: Obtiene solo las habilidades que pertenecen a un personaje en concreto (Ej: "Natalia")
        /// </summary>
        public List<AbilityModel> GetByOwnerCharacter(string owner)
        {
            var result = new List<AbilityModel>();

            using (var ctx = DbContext.GetInstance())
            {
                var query = "SELECT * FROM Abilities WHERE owner_character = @Owner";
                using (var command = new SQLiteCommand(query, ctx))
                {
                    command.Parameters.Add(new SQLiteParameter("@Owner", owner));
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(MapReaderToAbility(reader));
                        }
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Obtiene una habilidad por su ID
        /// </summary>
        public AbilityModel GetById(int Id)
        {
            AbilityModel ability = null;

            using (var ctx = DbContext.GetInstance())
            {
                var query = "SELECT * FROM Abilities WHERE id = @Id";
                using (var command = new SQLiteCommand(query, ctx))
                {
                    command.Parameters.Add(new SQLiteParameter("@Id", Id));
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ability = MapReaderToAbility(reader);
                        }
                    }
                }
            }
            return ability;
        }

        // ==========================================
        // MÉTODO AYUDANTE DE MAPEO (¡La Magia!)
        // ==========================================
        private AbilityModel MapReaderToAbility(SQLiteDataReader reader)
        {
            return new AbilityModel
            {
                Id = Convert.ToInt32(reader["id"]),
                ownerCharacter = reader["owner_character"].ToString(),
                nombre = reader["nombre"].ToString(),

                descripcion = reader["descripcion"].ToString(), // <--- NUEVO CAMPO AÑADIDO AQUÍ

                damage = Convert.ToInt32(reader["damage"]),
                healAmount = Convert.ToInt32(reader["heal_amount"]),
                targetsAllies = Convert.ToInt32(reader["targets_allies"]) == 1,
                manaCost = Convert.ToInt32(reader["mana_cost"]),

                shape = reader["shape"].ToString(),
                range = Convert.ToInt32(reader["range"]),

                aplicaEstado = Convert.ToInt32(reader["aplica_estado"]) == 1,
                tipoEstado = reader["tipo_estado"].ToString(),
                duracionEstado = Convert.ToInt32(reader["duracion_estado"]),
                potenciaEstado = Convert.ToInt32(reader["potencia_estado"]),

                moveOffset = new Vector2IntDTO
                {
                    x = Convert.ToInt32(reader["move_offset_x"]),
                    y = Convert.ToInt32(reader["move_offset_y"])
                },

                spawnOffset = new Vector3DTO
                {
                    x = Convert.ToSingle(reader["spawn_offset_x"]),
                    y = Convert.ToSingle(reader["spawn_offset_y"]),
                    z = Convert.ToSingle(reader["spawn_offset_z"])
                },

                prefabPath = reader["prefab_path"].ToString(),

                prefabPorCasilla = Convert.ToInt32(reader["prefab_por_casilla"]) == 1,
                secuencial = Convert.ToInt32(reader["secuencial"]) == 1,
                delayEntreCasillas = Convert.ToSingle(reader["delay_entre_casillas"]),
                esUnitarget = Convert.ToInt32(reader["es_unitarget"]) == 1,

                tipoMovimiento = reader["tipo_movimiento"].ToString()
            };
        }

        /// <summary>
        /// Añade una nueva habilidad a la BD 
        /// </summary>
        public AbilityModel Add(AbilityModel ability)
        {
            using (var ctx = DbContext.GetInstance())
            {
                // AÑADIDO 'descripcion' y '@desc'
                string query = @"INSERT INTO Abilities 
                    (owner_character, nombre, descripcion, damage, heal_amount, targets_allies, mana_cost, shape, range, aplica_estado, tipo_estado, duracion_estado, potencia_estado,
                     move_offset_x, move_offset_y, spawn_offset_x, spawn_offset_y, spawn_offset_z, prefab_path, prefab_por_casilla, 
                     secuencial, delay_entre_casillas, es_unitarget, tipo_movimiento) 
                    VALUES 
                    (@owner, @nombre, @desc, @dmg, @heal, @isAlly, @mana, @shape, @range, @aplica, @tipoest, @durest, @potest,
                     @mX, @mY, @sX, @sY, @sZ, @prefab, @porCasilla, @secuencial, @delay, @unitarget, @movimiento)";

                using (var command = new SQLiteCommand(query, ctx))
                {
                    command.Parameters.Add(new SQLiteParameter("@owner", ability.ownerCharacter));
                    command.Parameters.Add(new SQLiteParameter("@nombre", ability.nombre));

                    command.Parameters.Add(new SQLiteParameter("@desc", ability.descripcion)); // <--- NUEVO CAMPO

                    command.Parameters.Add(new SQLiteParameter("@dmg", ability.damage));
                    command.Parameters.Add(new SQLiteParameter("@heal", ability.healAmount));
                    command.Parameters.Add(new SQLiteParameter("@isAlly", ability.targetsAllies ? 1 : 0));
                    command.Parameters.Add(new SQLiteParameter("@mana", ability.manaCost));
                    command.Parameters.Add(new SQLiteParameter("@shape", ability.shape));
                    command.Parameters.Add(new SQLiteParameter("@range", ability.range));
                    command.Parameters.Add(new SQLiteParameter("@aplica", ability.aplicaEstado ? 1 : 0));
                    command.Parameters.Add(new SQLiteParameter("@tipoest", ability.tipoEstado));
                    command.Parameters.Add(new SQLiteParameter("@durest", ability.duracionEstado));
                    command.Parameters.Add(new SQLiteParameter("@potest", ability.potenciaEstado));

                    command.Parameters.Add(new SQLiteParameter("@mX", ability.moveOffset.x));
                    command.Parameters.Add(new SQLiteParameter("@mY", ability.moveOffset.y));
                    command.Parameters.Add(new SQLiteParameter("@sX", ability.spawnOffset.x));
                    command.Parameters.Add(new SQLiteParameter("@sY", ability.spawnOffset.y));
                    command.Parameters.Add(new SQLiteParameter("@sZ", ability.spawnOffset.z));

                    command.Parameters.Add(new SQLiteParameter("@prefab", ability.prefabPath));
                    command.Parameters.Add(new SQLiteParameter("@porCasilla", ability.prefabPorCasilla ? 1 : 0));
                    command.Parameters.Add(new SQLiteParameter("@secuencial", ability.secuencial ? 1 : 0));
                    command.Parameters.Add(new SQLiteParameter("@delay", ability.delayEntreCasillas));
                    command.Parameters.Add(new SQLiteParameter("@unitarget", ability.esUnitarget ? 1 : 0));
                    command.Parameters.Add(new SQLiteParameter("@movimiento", ability.tipoMovimiento));

                    command.ExecuteNonQuery();
                    command.CommandText = "SELECT last_insert_rowid()";
                    ability.Id = Convert.ToInt32(command.ExecuteScalar());
                }
            }
            return ability;
        }

        /// <summary>
        /// Elimina una habilidad
        /// </summary>
        public int Delete(int Id)
        {
            int rows_affected = 0;
            using (var ctx = DbContext.GetInstance())
            {
                string query = "DELETE FROM Abilities WHERE id = @Id";
                using (var command = new SQLiteCommand(query, ctx))
                {
                    command.Parameters.Add(new SQLiteParameter("@Id", Id));
                    rows_affected = command.ExecuteNonQuery();
                }
            }
            return rows_affected;
        }

        public bool Update(AbilityModel ability)
        {
            int rows_affected = 0;
            using (var ctx = DbContext.GetInstance())
            {
                // AÑADIDO 'descripcion = @desc'
                string query = @"UPDATE Abilities SET 
            owner_character = @owner, nombre = @nombre, descripcion = @desc, damage = @dmg, mana_cost = @mana, 
            shape = @shape, range = @range, aplica_estado = @aplica, tipo_estado = @tipoest, 
            duracion_estado = @durest, potencia_estado = @potest, move_offset_x = @mX, move_offset_y = @mY, 
            spawn_offset_x = @sX, spawn_offset_y = @sY, spawn_offset_z = @sZ, prefab_path = @prefab, 
            prefab_por_casilla = @porCasilla, secuencial = @secuencial, delay_entre_casillas = @delay, 
            es_unitarget = @unitarget, tipo_movimiento = @movimiento, 
            heal_amount = @heal, targets_allies = @isAlly
            WHERE id = @Id";

                using (var command = new SQLiteCommand(query, ctx))
                {
                    command.Parameters.Add(new SQLiteParameter("@Id", ability.Id));
                    command.Parameters.Add(new SQLiteParameter("@owner", ability.ownerCharacter));
                    command.Parameters.Add(new SQLiteParameter("@nombre", ability.nombre));

                    command.Parameters.Add(new SQLiteParameter("@desc", ability.descripcion));

                    command.Parameters.Add(new SQLiteParameter("@dmg", ability.damage));
                    command.Parameters.Add(new SQLiteParameter("@mana", ability.manaCost));
                    command.Parameters.Add(new SQLiteParameter("@shape", ability.shape));
                    command.Parameters.Add(new SQLiteParameter("@range", ability.range));
                    command.Parameters.Add(new SQLiteParameter("@aplica", ability.aplicaEstado ? 1 : 0));
                    command.Parameters.Add(new SQLiteParameter("@tipoest", ability.tipoEstado));
                    command.Parameters.Add(new SQLiteParameter("@durest", ability.duracionEstado));
                    command.Parameters.Add(new SQLiteParameter("@potest", ability.potenciaEstado));

                    command.Parameters.Add(new SQLiteParameter("@mX", ability.moveOffset.x));
                    command.Parameters.Add(new SQLiteParameter("@mY", ability.moveOffset.y));
                    command.Parameters.Add(new SQLiteParameter("@sX", ability.spawnOffset.x));
                    command.Parameters.Add(new SQLiteParameter("@sY", ability.spawnOffset.y));
                    command.Parameters.Add(new SQLiteParameter("@sZ", ability.spawnOffset.z));

                    command.Parameters.Add(new SQLiteParameter("@prefab", ability.prefabPath));
                    command.Parameters.Add(new SQLiteParameter("@porCasilla", ability.prefabPorCasilla ? 1 : 0));
                    command.Parameters.Add(new SQLiteParameter("@secuencial", ability.secuencial ? 1 : 0));
                    command.Parameters.Add(new SQLiteParameter("@delay", ability.delayEntreCasillas));
                    command.Parameters.Add(new SQLiteParameter("@unitarget", ability.esUnitarget ? 1 : 0));
                    command.Parameters.Add(new SQLiteParameter("@movimiento", ability.tipoMovimiento));

                    command.Parameters.Add(new SQLiteParameter("@heal", ability.healAmount));
                    command.Parameters.Add(new SQLiteParameter("@isAlly", ability.targetsAllies ? 1 : 0));

                    rows_affected = command.ExecuteNonQuery();
                }
            }
            return rows_affected > 0;
        }
    }
}