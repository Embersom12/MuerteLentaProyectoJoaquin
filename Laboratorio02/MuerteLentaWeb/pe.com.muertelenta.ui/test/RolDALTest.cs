using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace pe.com.muertelenta.ui.test
{
    public class RolDALTest
    {
        //prueba para el mostrar todo
        public static void findAllTest()
        {
            RolDAL dal = new RolDAL();
            List<RolBO> lista = dal.findAll();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista Completo de Roles");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.codrol} - Nombre: {item.nomrol} - Estado: {item.estrol}");
                }
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba para mostrar los habilitados
        public static void findAllCustomTest()
        {
            RolDAL dal = new RolDAL();
            List<RolBO> lista = dal.findAllCustom();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista de Roles Habilitados");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.codrol} - Nombre: {item.nomrol} - Estado: {item.estrol}");
                }
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba para registrar rol
        public static void addTest()
        {
            RolDAL dal = new RolDAL();
            RolBO obj = new RolBO
            {
                nomrol = "Prueba de Registro de Rol",
                estrol = true
            };
            bool resultado = dal.add(obj);
            Debug.WriteLine(resultado ? "Prueba de Registro de Rol Exitoso" : "Error al registrar");
        }

        //prueba para buscar
        public static void findByIdTest()
        {
            int id = 1;
            RolDAL dal = new RolDAL();
            RolBO obj = dal.findById(id);
            if (obj != null && obj.codrol > 0)
            {
                Debug.WriteLine("Busqueda de Rol");
                Debug.WriteLine($"Codigo: {obj.codrol} - Nombre: {obj.nomrol} - Estado: {obj.estrol}");
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba actualizar
        public static void updateTest()
        {
            RolDAL dal = new RolDAL();
            int id = 1;
            RolBO obj = new RolBO
            {
                codrol = 1,
                nomrol = "Prueba de Actualizacion de Rol",
                estrol = true
            };
            bool resultado = dal.update(obj, id);
            Debug.WriteLine(resultado ? "Prueba de Actualizacion de Rol Exitoso" : "Error al actualizar");
        }

        //prueba eliminar
        public static void deleteTest()
        {
            RolDAL dal = new RolDAL();
            int id = 1;
            bool resultado = dal.delete(id);
            Debug.WriteLine(resultado ? "Prueba de Eliminacion de Rol Exitoso" : "Error al eliminar");
        }

        //prueba habilitar
        public static void enableTest()
        {
            RolDAL dal = new RolDAL();
            int id = 1;
            bool resultado = dal.enable(id);
            Debug.WriteLine(resultado ? "Prueba de Habilitacion de Rol Exitoso" : "Error al habilitar");
        }
    }
}