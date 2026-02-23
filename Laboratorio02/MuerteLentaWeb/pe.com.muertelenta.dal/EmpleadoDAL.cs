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
    public class EmpleadoDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        private int res = 0;

        public List<EmpleadoBO> findAll()
        {
            throw new NotImplementedException();
        }

        //creamos una funcion para validar el empleado
        public EmpleadoBO login(EmpleadoBO obj)
        {
            EmpleadoBO lista = new EmpleadoBO();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ValidarEmpleado";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a buscar
                cmd.Parameters.AddWithValue("@usuario", obj.usuemp);
                cmd.Parameters.AddWithValue("@clave", obj.claemp);

                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    RolBO objrol = new RolBO();
                    lista.codemp = Convert.ToInt32(dr["codemp"]);
                    lista.nomemp = dr["nomemp"].ToString();
                    lista.apepemp = dr["apepemp"].ToString();
                    lista.apememp = dr["apememp"].ToString();
                    lista.usuemp = dr["usuemp"].ToString();

                    objrol.codrol = Convert.ToInt32(dr["codrol"]);
                    objrol.nomrol = dr["nomrol"].ToString();
                    lista.rol = objrol;

                    lista.estemp = Convert.ToBoolean(dr["estemp"]);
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
                //cerramos la conexion 
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public EmpleadoBO validar(string v1, string v2)
        {
            throw new NotImplementedException();
        }
    }
}
