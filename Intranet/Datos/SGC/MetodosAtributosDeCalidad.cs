using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosAtributosDeCalidad
    {
        #region Métodos públicos
        public static bool Insertar(sgcAtributosDeCalidad pAtributosDeCalidad, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcAtributosDeCalidad (fecha, idPlanta, idProducto, idTurno,  " +
                                                                              "numeroDeMuestra, vasosSegunEstuche, vasosEnEstuche, peso1, peso2, peso3, peso4, pesoEstuche, " +
                                                                              "filtracion, deformacionDeFondoBorde, bloqueo, contaminacionApreciable, espesorDeParedFondo, manchasDeMaterialQuemado, defectosSuperficiales, vetasDeColor, puntosNegros, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pAtributosDeCalidad.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "" + pAtributosDeCalidad.IdPlanta + ", " +
                                                               "" + pAtributosDeCalidad.IdProducto + ", " +
                                                               "" + pAtributosDeCalidad.IdTurno + ", " +
                                                               "" + pAtributosDeCalidad.NumeroDeMuestra + ", " +
                                                               "" + pAtributosDeCalidad.VasosSegunEstuche + ", " +
                                                               "" + pAtributosDeCalidad.VasosEnEstuche + ", " +
                                                               "" + (pAtributosDeCalidad.Peso1.HasValue ? pAtributosDeCalidad.Peso1.ToString().Replace(',', '.') : "null") + ", " +
                                                               "" + (pAtributosDeCalidad.Peso2.HasValue ? pAtributosDeCalidad.Peso2.ToString().Replace(',', '.') : "null") + ", " +
                                                               "" + (pAtributosDeCalidad.Peso3.HasValue ? pAtributosDeCalidad.Peso3.ToString().Replace(',', '.') : "null") + ", " +
                                                               "" + (pAtributosDeCalidad.Peso4.HasValue ? pAtributosDeCalidad.Peso4.ToString().Replace(',', '.') : "null") + ", " +
                                                               "" + (pAtributosDeCalidad.PesoEstuche.HasValue ? pAtributosDeCalidad.PesoEstuche.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                               "" + (pAtributosDeCalidad.Filtracion.HasValue ? pAtributosDeCalidad.Filtracion.ToString() : "null") + ", " +
                                                               "" + (pAtributosDeCalidad.DeformacionDeFondoBorde.HasValue ? pAtributosDeCalidad.DeformacionDeFondoBorde.ToString() : "null") + ", " +
                                                               "" + (pAtributosDeCalidad.Bloqueo.HasValue ? pAtributosDeCalidad.Bloqueo.ToString() : "null") + ", " +
                                                               "" + (pAtributosDeCalidad.ContaminacionApreciable.HasValue ? pAtributosDeCalidad.ContaminacionApreciable.ToString() : "null") + ", " +
                                                               "" + (pAtributosDeCalidad.EspesorDeParedFondo.HasValue ? pAtributosDeCalidad.EspesorDeParedFondo.ToString() : "null") + ", " +
                                                               "" + (pAtributosDeCalidad.ManchasDeMaterialQuemado.HasValue ? pAtributosDeCalidad.ManchasDeMaterialQuemado.ToString() : "null") + ", " +
                                                               "" + (pAtributosDeCalidad.DefectosSuperficiales.HasValue ? pAtributosDeCalidad.DefectosSuperficiales.ToString() : "null") + ", " +
                                                               "" + (pAtributosDeCalidad.VetasDeColor.HasValue ? pAtributosDeCalidad.VetasDeColor.ToString() : "null") + ", " +
                                                               "" + (pAtributosDeCalidad.PuntosNegros.HasValue ? pAtributosDeCalidad.PuntosNegros.ToString() : "null") + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pAtributosDeCalidad.Usuario + "')", pConexion.ConexionZupla);
            try
            {
                if(pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAtributosDeCalidad.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcAtributosDeCalidad pAtributosDeCalidad, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcAtributosDeCalidad " +
                                                       "set fecha = '" + pAtributosDeCalidad.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "idPlanta = " + pAtributosDeCalidad.IdPlanta + ", " +
                                                           "idProducto = " + pAtributosDeCalidad.IdProducto + ", " +
                                                           "idTurno = " + pAtributosDeCalidad.IdTurno + ", " +
                                                           "numeroDeMuestra = " + pAtributosDeCalidad.NumeroDeMuestra + ", " +
                                                           "vasosSegunEstuche = " + pAtributosDeCalidad.VasosSegunEstuche + ", " +
                                                           "vasosEnEstuche = " + pAtributosDeCalidad.VasosEnEstuche + ", " +
                                                           "peso1 = " + (pAtributosDeCalidad.Peso1.HasValue ? pAtributosDeCalidad.Peso1.ToString().Replace(',', '.') : "null") + ", " +
                                                           "peso2 = " + (pAtributosDeCalidad.Peso2.HasValue ? pAtributosDeCalidad.Peso2.ToString().Replace(',', '.') : "null") + ", " +
                                                           "peso3 = " + (pAtributosDeCalidad.Peso3.HasValue ? pAtributosDeCalidad.Peso3.ToString().Replace(',', '.') : "null") + ", " +
                                                           "peso4 = " + (pAtributosDeCalidad.Peso4.HasValue ? pAtributosDeCalidad.Peso4.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesoEstuche = " + (pAtributosDeCalidad.PesoEstuche.HasValue ? pAtributosDeCalidad.PesoEstuche.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "filtracion = " + (pAtributosDeCalidad.Filtracion.HasValue ? pAtributosDeCalidad.Filtracion.ToString() : "null") + ", " +
                                                           "deformacionDeFondoBorde = " + (pAtributosDeCalidad.DeformacionDeFondoBorde.HasValue ? pAtributosDeCalidad.DeformacionDeFondoBorde.ToString() : "null") + ", " +
                                                           "bloqueo = " + (pAtributosDeCalidad.Bloqueo.HasValue ? pAtributosDeCalidad.Bloqueo.ToString() : "null") + ", " +
                                                           "contaminacionApreciable = " + (pAtributosDeCalidad.ContaminacionApreciable.HasValue ? pAtributosDeCalidad.ContaminacionApreciable.ToString() : "null") + ", " +
                                                           "espesorDeParedFondo = " + (pAtributosDeCalidad.EspesorDeParedFondo.HasValue ? pAtributosDeCalidad.EspesorDeParedFondo.ToString() : "null") + ", " +
                                                           "manchasDeMaterialQuemado = " + (pAtributosDeCalidad.ManchasDeMaterialQuemado.HasValue ? pAtributosDeCalidad.ManchasDeMaterialQuemado.ToString() : "null") + ", " +
                                                           "defectosSuperficiales = " + (pAtributosDeCalidad.DefectosSuperficiales.HasValue ? pAtributosDeCalidad.DefectosSuperficiales.ToString() : "null") + ", " +
                                                           "vetasDeColor = " + (pAtributosDeCalidad.VetasDeColor.HasValue ? pAtributosDeCalidad.VetasDeColor.ToString() : "null") + ", " +
                                                           "puntosNegros = " + (pAtributosDeCalidad.PuntosNegros.HasValue ? pAtributosDeCalidad.PuntosNegros.ToString() : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pAtributosDeCalidad.Usuario + "' " +
                                                       "where id = " + pAtributosDeCalidad.Id, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comActualizar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAtributosDeCalidad.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pId, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcAtributosDeCalidad " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comBorrar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorBorrandoRegistro, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static sgcAtributosDeCalidad Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcAtributosDeCalidad " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcAtributosDeCalidad _AtributosDeCalidad = new sgcAtributosDeCalidad
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        IdPlanta = int.Parse(dr["IdPlanta"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdTurno = int.Parse(dr["IdTurno"].ToString()),
                        NumeroDeMuestra = int.Parse(dr["NumeroDeMuestra"].ToString()),
                        VasosSegunEstuche = int.Parse(dr["VasosSegunEstuche"].ToString()),
                        VasosEnEstuche = int.Parse(dr["VasosEnEstuche"].ToString()),
                        Peso1 = dr["peso1"].ToString() != "" ? decimal.Parse(dr["Peso1"].ToString()) : (decimal?)null,
                        Peso2 = dr["peso2"].ToString() != "" ? decimal.Parse(dr["Peso2"].ToString()) : (decimal?)null,
                        Peso3 = dr["peso3"].ToString() != "" ? decimal.Parse(dr["Peso3"].ToString()) : (decimal?)null,
                        Peso4 = dr["peso4"].ToString() != "" ? decimal.Parse(dr["Peso4"].ToString()) : (decimal?)null,
                        PesoEstuche = dr["PesoEstuche"].ToString() != "" ? decimal.Parse(dr["PesoEstuche"].ToString()) : (decimal?)null,
                        Filtracion = dr["Filtracion"].ToString() != "" ? int.Parse(dr["Filtracion"].ToString()) : (int?)null,
                        DeformacionDeFondoBorde = dr["DeformacionDeFondoBorde"].ToString() != "" ? int.Parse(dr["DeformacionDeFondoBorde"].ToString()) : (int?)null,
                        Bloqueo = dr["Bloqueo"].ToString() != "" ? int.Parse(dr["Bloqueo"].ToString()) : (int?)null,
                        ContaminacionApreciable = dr["ContaminacionApreciable"].ToString() != "" ? int.Parse(dr["ContaminacionApreciable"].ToString()) : (int?)null,
                        EspesorDeParedFondo = dr["EspesorDeParedFondo"].ToString() != "" ? int.Parse(dr["EspesorDeParedFondo"].ToString()) : (int?)null,
                        ManchasDeMaterialQuemado = dr["ManchasDeMaterialQuemado"].ToString() != "" ? int.Parse(dr["ManchasDeMaterialQuemado"].ToString()) : (int?)null,
                        DefectosSuperficiales = dr["DefectosSuperficiales"].ToString() != "" ? int.Parse(dr["DefectosSuperficiales"].ToString()) : (int?)null,
                        VetasDeColor = dr["VetasDeColor"].ToString() != "" ? int.Parse(dr["VetasDeColor"].ToString()) : (int?)null,
                        PuntosNegros = dr["PuntosNegros"].ToString() != "" ? int.Parse(dr["PuntosNegros"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _AtributosDeCalidad;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<sgcAtributosDeCalidad> BuscarPorFechaPlantaProductoTurno(DateTime pFecha, int pIdPlanta, int pIdProducto, int pIdTurno, Conexion pConexion)
        {
            List<sgcAtributosDeCalidad> _almacens = new List<sgcAtributosDeCalidad>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcAtributosDeCalidad " +
                "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                      "idPlanta = " + pIdPlanta + " and " +
                      "idProducto = " + pIdProducto + " and " +
                      "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcAtributosDeCalidad _AtributosDeCalidad = new sgcAtributosDeCalidad
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        IdPlanta = int.Parse(dr["IdPlanta"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdTurno = int.Parse(dr["IdTurno"].ToString()),
                        NumeroDeMuestra = int.Parse(dr["NumeroDeMuestra"].ToString()),
                        VasosSegunEstuche = int.Parse(dr["VasosSegunEstuche"].ToString()),
                        VasosEnEstuche = int.Parse(dr["VasosEnEstuche"].ToString()),
                        Peso1 = dr["peso1"].ToString() != "" ? decimal.Parse(dr["Peso1"].ToString()) : (decimal?)null,
                        Peso2 = dr["peso2"].ToString() != "" ? decimal.Parse(dr["Peso2"].ToString()) : (decimal?)null,
                        Peso3 = dr["peso3"].ToString() != "" ? decimal.Parse(dr["Peso3"].ToString()) : (decimal?)null,
                        Peso4 = dr["peso4"].ToString() != "" ? decimal.Parse(dr["Peso4"].ToString()) : (decimal?)null,
                        PesoEstuche = dr["PesoEstuche"].ToString() != "" ? decimal.Parse(dr["PesoEstuche"].ToString()) : (decimal?)null,
                        Filtracion = dr["Filtracion"].ToString() != "" ? int.Parse(dr["Filtracion"].ToString()) : (int?)null,
                        DeformacionDeFondoBorde = dr["DeformacionDeFondoBorde"].ToString() != "" ? int.Parse(dr["DeformacionDeFondoBorde"].ToString()) : (int?)null,
                        Bloqueo = dr["Bloqueo"].ToString() != "" ? int.Parse(dr["Bloqueo"].ToString()) : (int?)null,
                        ContaminacionApreciable = dr["ContaminacionApreciable"].ToString() != "" ? int.Parse(dr["ContaminacionApreciable"].ToString()) : (int?)null,
                        EspesorDeParedFondo = dr["EspesorDeParedFondo"].ToString() != "" ? int.Parse(dr["EspesorDeParedFondo"].ToString()) : (int?)null,
                        ManchasDeMaterialQuemado = dr["ManchasDeMaterialQuemado"].ToString() != "" ? int.Parse(dr["ManchasDeMaterialQuemado"].ToString()) : (int?)null,
                        DefectosSuperficiales = dr["DefectosSuperficiales"].ToString() != "" ? int.Parse(dr["DefectosSuperficiales"].ToString()) : (int?)null,
                        VetasDeColor = dr["VetasDeColor"].ToString() != "" ? int.Parse(dr["VetasDeColor"].ToString()) : (int?)null,
                        PuntosNegros = dr["PuntosNegros"].ToString() != "" ? int.Parse(dr["PuntosNegros"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_AtributosDeCalidad);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sgcAtributosDeCalidad> BuscarPorMes(int pMes, int pAno, Conexion pConexion)
        {
            List<sgcAtributosDeCalidad> _almacens = new List<sgcAtributosDeCalidad>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcAtributosDeCalidad " +
                "where month(fecha) = " + pMes + " and " +
                      "year(fecha) = " + pAno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcAtributosDeCalidad _AtributosDeCalidad = new sgcAtributosDeCalidad
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        IdPlanta = int.Parse(dr["IdPlanta"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdTurno = int.Parse(dr["IdTurno"].ToString()),
                        NumeroDeMuestra = int.Parse(dr["NumeroDeMuestra"].ToString()),
                        VasosSegunEstuche = int.Parse(dr["VasosSegunEstuche"].ToString()),
                        VasosEnEstuche = int.Parse(dr["VasosEnEstuche"].ToString()),
                        Peso1 = dr["peso1"].ToString() != "" ? decimal.Parse(dr["Peso1"].ToString()) : (decimal?)null,
                        Peso2 = dr["peso2"].ToString() != "" ? decimal.Parse(dr["Peso2"].ToString()) : (decimal?)null,
                        Peso3 = dr["peso3"].ToString() != "" ? decimal.Parse(dr["Peso3"].ToString()) : (decimal?)null,
                        Peso4 = dr["peso4"].ToString() != "" ? decimal.Parse(dr["Peso4"].ToString()) : (decimal?)null,
                        PesoEstuche = dr["PesoEstuche"].ToString() != "" ? decimal.Parse(dr["PesoEstuche"].ToString()) : (decimal?)null,
                        Filtracion = dr["Filtracion"].ToString() != "" ? int.Parse(dr["Filtracion"].ToString()) : (int?)null,
                        DeformacionDeFondoBorde = dr["DeformacionDeFondoBorde"].ToString() != "" ? int.Parse(dr["DeformacionDeFondoBorde"].ToString()) : (int?)null,
                        Bloqueo = dr["Bloqueo"].ToString() != "" ? int.Parse(dr["Bloqueo"].ToString()) : (int?)null,
                        ContaminacionApreciable = dr["ContaminacionApreciable"].ToString() != "" ? int.Parse(dr["ContaminacionApreciable"].ToString()) : (int?)null,
                        EspesorDeParedFondo = dr["EspesorDeParedFondo"].ToString() != "" ? int.Parse(dr["EspesorDeParedFondo"].ToString()) : (int?)null,
                        ManchasDeMaterialQuemado = dr["ManchasDeMaterialQuemado"].ToString() != "" ? int.Parse(dr["ManchasDeMaterialQuemado"].ToString()) : (int?)null,
                        DefectosSuperficiales = dr["DefectosSuperficiales"].ToString() != "" ? int.Parse(dr["DefectosSuperficiales"].ToString()) : (int?)null,
                        VetasDeColor = dr["VetasDeColor"].ToString() != "" ? int.Parse(dr["VetasDeColor"].ToString()) : (int?)null,
                        PuntosNegros = dr["PuntosNegros"].ToString() != "" ? int.Parse(dr["PuntosNegros"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_AtributosDeCalidad);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sgcAtributosDeCalidad> ObtenerTodos(Conexion pConexion)
        {
            List<sgcAtributosDeCalidad> _almacens = new List<sgcAtributosDeCalidad>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcAtributosDeCalidad", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcAtributosDeCalidad _AtributosDeCalidad = new sgcAtributosDeCalidad
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        IdPlanta = int.Parse(dr["IdPlanta"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdTurno = int.Parse(dr["IdTurno"].ToString()),
                        NumeroDeMuestra = int.Parse(dr["NumeroDeMuestra"].ToString()),
                        VasosSegunEstuche = int.Parse(dr["VasosSegunEstuche"].ToString()),
                        VasosEnEstuche = int.Parse(dr["VasosEnEstuche"].ToString()),
                        Peso1 = dr["peso1"].ToString() != "" ? decimal.Parse(dr["Peso1"].ToString()) : (decimal?)null,
                        Peso2 = dr["peso2"].ToString() != "" ? decimal.Parse(dr["Peso2"].ToString()) : (decimal?)null,
                        Peso3 = dr["peso3"].ToString() != "" ? decimal.Parse(dr["Peso3"].ToString()) : (decimal?)null,
                        Peso4 = dr["peso4"].ToString() != "" ? decimal.Parse(dr["Peso4"].ToString()) : (decimal?)null,
                        PesoEstuche = dr["PesoEstuche"].ToString() != "" ? decimal.Parse(dr["PesoEstuche"].ToString()) : (decimal?)null,
                        Filtracion = dr["Filtracion"].ToString() != "" ? int.Parse(dr["Filtracion"].ToString()) : (int?)null,
                        DeformacionDeFondoBorde = dr["DeformacionDeFondoBorde"].ToString() != "" ? int.Parse(dr["DeformacionDeFondoBorde"].ToString()) : (int?)null,
                        Bloqueo = dr["Bloqueo"].ToString() != "" ? int.Parse(dr["Bloqueo"].ToString()) : (int?)null,
                        ContaminacionApreciable = dr["ContaminacionApreciable"].ToString() != "" ? int.Parse(dr["ContaminacionApreciable"].ToString()) : (int?)null,
                        EspesorDeParedFondo = dr["EspesorDeParedFondo"].ToString() != "" ? int.Parse(dr["EspesorDeParedFondo"].ToString()) : (int?)null,
                        ManchasDeMaterialQuemado = dr["ManchasDeMaterialQuemado"].ToString() != "" ? int.Parse(dr["ManchasDeMaterialQuemado"].ToString()) : (int?)null,
                        DefectosSuperficiales = dr["DefectosSuperficiales"].ToString() != "" ? int.Parse(dr["DefectosSuperficiales"].ToString()) : (int?)null,
                        VetasDeColor = dr["VetasDeColor"].ToString() != "" ? int.Parse(dr["VetasDeColor"].ToString()) : (int?)null,
                        PuntosNegros = dr["PuntosNegros"].ToString() != "" ? int.Parse(dr["PuntosNegros"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_AtributosDeCalidad);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}