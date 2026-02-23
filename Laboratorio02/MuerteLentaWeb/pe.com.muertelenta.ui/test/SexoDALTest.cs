using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace pe.com.muertelenta.ui.test
{
    public class SexoDALTest
    {
        //prueba para el mostrar todo
        public static void findAllTest()
        {
            SexoDAL dal = new SexoDAL();
            List<SexoBO> lista = dal.findAll();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista Completo de Sexos");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.codsex} - Nombre: {item.nomsex} - Estado: {item.estsex}");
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
            SexoDAL dal = new SexoDAL();
            List<SexoBO> lista = dal.findAllCustom();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista de Sexos Habilitados");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.codsex} - Nombre: {item.nomsex} - Estado: {item.estsex}");
                }
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba para registrar sexo
        public static void addTest()
        {
            SexoDAL dal = new SexoDAL();
            SexoBO obj = new SexoBO
            {
                nomsex = "Prueba de Registro de Sexo",
                estsex = true
            };
            bool resultado = dal.add(obj);
            Debug.WriteLine(resultado ? "Prueba de Registro de Sexo Exitoso" : "Error al registrar");
        }

        //prueba para buscar
        public static void findByIdTest()
        {
            int id = 1;
            SexoDAL dal = new SexoDAL();
            SexoBO obj = dal.findById(id);
            if (obj != null && obj.codsex > 0)
            {
                Debug.WriteLine("Busqueda de Sexo");
                Debug.WriteLine($"Codigo: {obj.codsex} - Nombre: {obj.nomsex} - Estado: {obj.estsex}");
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba actualizar
        public static void updateTest()
        {
            SexoDAL dal = new SexoDAL();
            int id = 1;
            SexoBO obj = new SexoBO
            {
                codsex = 1,
                nomsex = "Prueba de Actualizacion de Sexo",
                estsex = true
            };
            bool resultado = dal.update(obj, id);
            Debug.WriteLine(resultado ? "Prueba de Actualizacion de Sexo Exitoso" : "Error al actualizar");
        }

        //prueba eliminar
        public static void deleteTest()
        {
            SexoDAL dal = new SexoDAL();
            int id = 1;
            bool resultado = dal.delete(id);
            Debug.WriteLine(resultado ? "Prueba de Eliminacion de Sexo Exitoso" : "Error al eliminar");
        }

        //prueba habilitar
        public static void enableTest()
        {
            SexoDAL dal = new SexoDAL();
            int id = 1;
            bool resultado = dal.enable(id);
            Debug.WriteLine(resultado ? "Prueba de Habilitacion de Sexo Exitoso" : "Error al habilitar");
        }
    }
}