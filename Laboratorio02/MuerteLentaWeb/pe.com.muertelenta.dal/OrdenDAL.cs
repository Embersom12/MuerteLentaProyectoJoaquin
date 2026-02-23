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
    public class OrdenDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        private int res = 0;

        public bool add(OrdenBO obj)
        {
            throw new NotImplementedException();
        }

        public bool delete(int id)
        {
            throw new NotImplementedException();
        }

        public bool enable(int id)
        {
            throw new NotImplementedException();
        }

        public List<OrdenBO> findAll()
        {
            List<OrdenBO> lista = new List<OrdenBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarOrdenDetalle";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    OrdenBO obj = new OrdenBO();
                    EmpleadoBO objemp = new EmpleadoBO();
                    ClienteBO objcli = new ClienteBO();

                    obj.codord = Convert.ToInt32(dr["codord"]);
                    obj.fechaord = Convert.ToDateTime(dr["fechaord"].ToString());
                    obj.total = Convert.ToDecimal(dr["subtotal"].ToString());
                    obj.estord = Convert.ToBoolean(dr["estord"]);

                    //para las claves foraneas
                    //cliente
                    objcli.nomcli = dr["nomcli"].ToString();
                    objcli.apepcli = dr["apepcli"].ToString();
                    objcli.apemcli = dr["apemcli"].ToString();
                    obj.cliente = objcli;

                    //empleado
                    objemp.nomemp = dr["nomemp"].ToString();
                    objemp.apepemp = dr["apepemp"].ToString();
                    objemp.apememp = dr["apememp"].ToString();
                    obj.empleado = objemp;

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

        public OrdenBO findById(int id)
        {
            throw new NotImplementedException();
        }

        public int setCode()
        {
            throw new NotImplementedException();
        }

        public bool update(OrdenBO obj, int id)
        {
            throw new NotImplementedException();
        }
    }
}
