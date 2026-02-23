using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace pe.com.muertelenta.ui.test
{
    public class EmpleadoDALTest
    {
        //prueba validar empleado (login)
        public static void validarTest()
        {
            EmpleadoDAL dal = new EmpleadoDAL();
            EmpleadoBO obj = dal.validar("mhuapalla", "123456");

            if (obj != null && obj.codemp > 0)
            {
                Debug.WriteLine("Validacion de Empleado");
                Debug.WriteLine($"Codigo: {obj.codemp} - Nombre: {obj.nomemp} - Usuario: {obj.usuemp} - Rol: {obj.rol.nomrol}");
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba para mostrar empleados
        public static void findAllTest()
        {
            EmpleadoDAL dal = new EmpleadoDAL();
            List<EmpleadoBO> lista = dal.findAll();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista Completo de Empleados");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.codemp} - Nombre: {item.nomemp} {item.apepemp} - Usuario: {item.usuemp} - Rol: {item.rol.nomrol}");
                }
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }
    }
}