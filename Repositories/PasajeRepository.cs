using Microsoft.Data.SqlClient;
using System.Data;
using T2CAMPOSCRUZJHOSEPANTONY.Data;
using T2CAMPOSCRUZJHOSEPANTONY.Models.Dtos;
using T2CAMPOSCRUZJHOSEPANTONY.Models.Entities;

namespace T2CAMPOSCRUZJHOSEPANTONY.Repositories
{
    public class PasajeRepository : IPasajeRepository
    {
        private readonly ConexionBD _conexion;

        public PasajeRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<PasajeEntity>> GetPasajes()
        {
            var lista = new List<PasajeEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("usp_ListarPasajes", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new PasajeEntity
                            {
                                id_pasaje = Convert.ToInt32(reader["id_pasaje"]),
                                fecha_compra = Convert.ToDateTime(reader["fecha_compra"]),
                                precio_pagado = Convert.ToDecimal(reader["precio_pagado"]),
                                estado = Convert.ToString(reader["estado"]) ?? string.Empty,
                                id_pasajero = Convert.ToInt32(reader["id_pasajero"]),
                                nompasajero = Convert.ToString(reader["nompasajero"]) ?? string.Empty,
                                id_vuelo = Convert.ToInt32(reader["id_vuelo"]),
                                ruta = Convert.ToString(reader["ruta"]) ?? string.Empty,
                                aerolinea = Convert.ToString(reader["aerolinea"]) ?? string.Empty,
                                fecha_salida = Convert.ToDateTime(reader["fecha_salida"])
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public async Task<List<PasajeroEntity>> GetPasajeros()
        {
            var lista = new List<PasajeroEntity>();

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("usp_ListarPasajeros", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new PasajeroEntity
                            {
                                id_pasajero = Convert.ToInt32(reader["id_pasajero"]),
                                nompasajero = Convert.ToString(reader["nompasajero"]) ?? string.Empty
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public async Task<PasajeEntity?> GetPasajePorId(int id_pasaje)
        {
            PasajeEntity? pasaje = null;

            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("usp_ObtenerPasaje", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_pasaje", id_pasaje);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            pasaje = new PasajeEntity
                            {
                                id_pasaje = Convert.ToInt32(reader["id_pasaje"]),
                                fecha_compra = Convert.ToDateTime(reader["fecha_compra"]),
                                precio_pagado = Convert.ToDecimal(reader["precio_pagado"]),
                                estado = Convert.ToString(reader["estado"]) ?? string.Empty,
                                id_pasajero = Convert.ToInt32(reader["id_pasajero"]),
                                nompasajero = Convert.ToString(reader["nompasajero"]) ?? string.Empty,
                                id_vuelo = Convert.ToInt32(reader["id_vuelo"]),
                                ruta = Convert.ToString(reader["ruta"]) ?? string.Empty,
                                aerolinea = Convert.ToString(reader["aerolinea"]) ?? string.Empty,
                                fecha_salida = Convert.ToDateTime(reader["fecha_salida"])
                            };
                        }
                    }
                }
            }

            return pasaje;
        }

        public async Task<bool> ActualizarPasaje(PasajeUpdateDto dto)
        {
            using (SqlConnection ctx = _conexion.ObtenerConexion())
            {
                await ctx.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("usp_ActualizarPasaje", ctx))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_pasaje", dto.id_pasaje);
                    cmd.Parameters.AddWithValue("@id_pasajero", dto.id_pasajero);
                    cmd.Parameters.AddWithValue("@id_vuelo", dto.id_vuelo);
                    cmd.Parameters.AddWithValue("@fecha_compra", dto.fecha_compra);
                    cmd.Parameters.AddWithValue("@precio_pagado", dto.precio_pagado);
                    cmd.Parameters.AddWithValue("@estado", dto.estado);

                    int filas = await cmd.ExecuteNonQueryAsync();
                    return filas > 0;
                }
            }
        }
    }
}
