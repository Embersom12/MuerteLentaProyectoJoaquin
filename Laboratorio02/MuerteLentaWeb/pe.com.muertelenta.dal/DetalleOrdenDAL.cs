using pe.com.muertelenta.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class DetalleOrdenDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        private int res = 0;

        //mostrar detalles de orden
        public List<DetalleOrdenBO> findAll()
        {
            List<DetalleOrdenBO> lista = new List<DetalleOrdenBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarDetalleOrden";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DetalleOrdenBO obj = new DetalleOrdenBO();
                    OrdenBO objord = new OrdenBO();
                    PlatoBO objplat = new PlatoBO();

                    obj.coddetord = Convert.ToInt32(dr["coddetord"]);
                    obj.codord = Convert.ToInt32(dr["codord"]);
                    obj.codplat = Convert.ToInt32(dr["codplat"]);
                    obj.cantidad = Convert.ToInt32(dr["cantidad"]);
                    obj.precio = Convert.ToDecimal(dr["precio"]);

                    //Orden
                    objord.codord = Convert.ToInt32(dr["codord"]);
                    obj.orden = objord;

                    //Plato
                    objplat.nombre = dr["nomplat"].ToString();
                    objplat.preplat = Convert.ToDecimal(dr["preplat"]);
                    obj.plato = objplat;

                    lista.Add(obj);
                }
                return lista;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //creamos una funcion para registrar un detalle de orden
        public bool add(DetalleOrdenBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarDetalleOrden";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codord", obj.codord);
                cmd.Parameters.AddWithValue("@codplat", obj.codplat);
                cmd.Parameters.AddWithValue("@cantidad", obj.cantidad);
                cmd.Parameters.AddWithValue("@precio", obj.precio);

                res = cmd.ExecuteNonQuery();
                return res == 1 ? true : false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //creamos una funcion para buscar por codigo
        public DetalleOrdenBO findById(int id)
        {
            DetalleOrdenBO obj = new DetalleOrdenBO();
            OrdenBO objord = new OrdenBO();
            PlatoBO objplat = new PlatoBO();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarDetalleOrdenXCodigo";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codigo", id);

                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    obj.coddetord = Convert.ToInt32(dr["coddetord"]);
                    obj.codord = Convert.ToInt32(dr["codord"]);
                    obj.codplat = Convert.ToInt32(dr["codplat"]);
                    obj.cantidad = Convert.ToInt32(dr["cantidad"]);
                    obj.precio = Convert.ToDecimal(dr["precio"]);

                    //Orden
                    objord.codord = Convert.ToInt32(dr["codord"]);
                    obj.orden = objord;

                    //Plato
                    objplat.nombre = dr["nomplat"].ToString();
                    objplat.preplat = Convert.ToDecimal(dr["preplat"]);
                    obj.plato = objplat;
                }
                return obj;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //creamos una funcion para actualizar un detalle de orden
        public bool update(DetalleOrdenBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarDetalleOrden";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codigo", id);
                cmd.Parameters.AddWithValue("@codord", obj.codord);
                cmd.Parameters.AddWithValue("@codplat", obj.codplat);
                cmd.Parameters.AddWithValue("@cantidad", obj.cantidad);
                cmd.Parameters.AddWithValue("@precio", obj.precio);

                res = cmd.ExecuteNonQuery();
                return res == 1 ? true : false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //creamos una funcion para eliminar un detalle de orden
        public bool delete(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarDetalleOrden";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();
                return res == 1 ? true : false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //creamos una funcion para obtener siguiente codigo
        public int setCode()
        {
            int code = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoDetalleOrden";
                cmd.Connection = objconexion.Conectar();
                object res = cmd.ExecuteScalar();

                if (res != null)
                {
                    code = Convert.ToInt32(res);
                }
                return code;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                return 0;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }
    }
}