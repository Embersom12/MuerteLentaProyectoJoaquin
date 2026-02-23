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
    public class ClienteDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        private int res = 0;

        //mostrar clientes habilitados
        public List<ClienteBO> findAll()
        {
            List<ClienteBO> lista = new List<ClienteBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarCliente";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ClienteBO obj = new ClienteBO();
                    DistritoBO objdis = new DistritoBO();
                    SexoBO objsex = new SexoBO();
                    TipoDocumentoBO objtp = new TipoDocumentoBO();

                    obj.codcli = Convert.ToInt32(dr["codcli"]);
                    obj.nomcli = dr["nomcli"].ToString();
                    obj.apepcli = dr["apepcli"].ToString();
                    obj.apemcli = dr["apemcli"].ToString();
                    obj.numdoc = dr["numdoc"].ToString();
                    obj.feccli = Convert.ToDateTime(dr["feccli"]);
                    obj.dircli = dr["dircli"].ToString();
                    obj.telcli = dr["telcli"].ToString();
                    obj.celcli = dr["celcli"].ToString();
                    obj.corcli = dr["corcli"].ToString();
                    obj.estcli = Convert.ToBoolean(dr["estcli"]);
                    obj.coddis = Convert.ToInt32(dr["coddis"] ?? 0);
                    obj.codsex = Convert.ToInt32(dr["codsex"] ?? 0);
                    obj.codtipd = Convert.ToInt32(dr["codtipd"] ?? 0);

                    //Distrito
                    objdis.nomdis = dr["nomdis"].ToString();
                    obj.distrito = objdis;

                    //Sexo
                    objsex.nomsex = dr["nomsex"].ToString();
                    obj.sexo = objsex;

                    //TipoDocumento
                    objtp.nomtipd = dr["nomtipd"].ToString();
                    obj.tipoDocumento = objtp;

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

        //creamos una funcion para registrar los clientes
        public bool add(ClienteBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarCliente";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@nombre", obj.nomcli);
                cmd.Parameters.AddWithValue("@apellidopaterno", obj.apepcli);
                cmd.Parameters.AddWithValue("@apellidomaterno", obj.apemcli);
                cmd.Parameters.AddWithValue("@numdoc", obj.numdoc);
                cmd.Parameters.AddWithValue("@fecha", obj.feccli);
                cmd.Parameters.AddWithValue("@direccion", obj.dircli);
                cmd.Parameters.AddWithValue("@telefono", obj.telcli);
                cmd.Parameters.AddWithValue("@celular", obj.celcli);
                cmd.Parameters.AddWithValue("@correo", obj.corcli);
                cmd.Parameters.AddWithValue("@estado", obj.estcli);
                cmd.Parameters.AddWithValue("@coddis", obj.distrito.coddis);
                cmd.Parameters.AddWithValue("@codsex", obj.sexo.codsex);
                cmd.Parameters.AddWithValue("@codtipd", obj.tipoDocumento.codtipd);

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
        public ClienteBO findById(int id)
        {
            ClienteBO obj = new ClienteBO();
            DistritoBO objdis = new DistritoBO();
            SexoBO objsex = new SexoBO();
            TipoDocumentoBO objtp = new TipoDocumentoBO();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarClienteXCodigo";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codigo", id);

                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    obj.codcli = Convert.ToInt32(dr["codcli"]);
                    obj.nomcli = dr["nomcli"].ToString();
                    obj.apepcli = dr["apepcli"].ToString();
                    obj.apemcli = dr["apemcli"].ToString();
                    obj.numdoc = dr["numdoc"].ToString();
                    obj.feccli = Convert.ToDateTime(dr["feccli"]);
                    obj.dircli = dr["dircli"].ToString();
                    obj.telcli = dr["telcli"].ToString();
                    obj.celcli = dr["celcli"].ToString();
                    obj.corcli = dr["corcli"].ToString();
                    obj.estcli = Convert.ToBoolean(dr["estcli"]);
                    obj.coddis = Convert.ToInt32(dr["coddis"] ?? 0);
                    obj.codsex = Convert.ToInt32(dr["codsex"] ?? 0);
                    obj.codtipd = Convert.ToInt32(dr["codtipd"] ?? 0);

                    //Distrito
                    objdis.nomdis = dr["nomdis"].ToString();
                    obj.distrito = objdis;

                    //Sexo
                    objsex.nomsex = dr["nomsex"].ToString();
                    obj.sexo = objsex;

                    //TipoDocumento
                    objtp.nomtipd = dr["nomtipd"].ToString();
                    obj.tipoDocumento = objtp;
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

        //creamos una funcion para actualizar los clientes
        public bool update(ClienteBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarCliente";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codigo", id);
                cmd.Parameters.AddWithValue("@nombre", obj.nomcli);
                cmd.Parameters.AddWithValue("@apellidopaterno", obj.apepcli);
                cmd.Parameters.AddWithValue("@apellidomaterno", obj.apemcli);
                cmd.Parameters.AddWithValue("@numdoc", obj.numdoc);
                cmd.Parameters.AddWithValue("@fecha", obj.feccli);
                cmd.Parameters.AddWithValue("@direccion", obj.dircli);
                cmd.Parameters.AddWithValue("@telefono", obj.telcli);
                cmd.Parameters.AddWithValue("@celular", obj.celcli);
                cmd.Parameters.AddWithValue("@correo", obj.corcli);
                cmd.Parameters.AddWithValue("@estado", obj.estcli);
                cmd.Parameters.AddWithValue("@coddis", obj.distrito.coddis);
                cmd.Parameters.AddWithValue("@codsex", obj.sexo.codsex);
                cmd.Parameters.AddWithValue("@codtipd", obj.tipoDocumento.codtipd);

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

        //creamos una funcion para eliminar los clientes
        public bool delete(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarCliente";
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

        //creamos una funcion para habilitar los clientes
        public bool enable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_HabilitarCliente";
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

        //creamos una funcion para mostrar el codigo siguiente del cliente
        public int setCode()
        {
            int code = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoCliente";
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