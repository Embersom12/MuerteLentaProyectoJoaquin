using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace pe.com.muertelenta.ui.test
{
    public class DistritoDALTest
    {
        //prueba para el mostrar todo
        public static void findAllTest()
        {
            DistritoDAL dal = new DistritoDAL();
            List<DistritoBO> lista = dal.findAll();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista Completo de Distritos");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.coddis} - Nombre: {item.nomdis} - Estado: {item.estdis}");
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
            DistritoDAL dal = new DistritoDAL();
            List<DistritoBO> lista = dal.findAllCustom();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista de Distritos Habilitados");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.coddis} - Nombre: {item.nomdis} - Estado: {item.estdis}");
                }
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba para registrar distrito
        public static void addTest()
        {
            DistritoDAL dal = new DistritoDAL();
            DistritoBO obj = new DistritoBO
            {
                nomdis = "Prueba de Registro de Distrito",
                estdis = true
            };
            bool resultado = dal.add(obj);
            Debug.WriteLine(resultado ? "Prueba de Registro de Distrito Exitoso" : "Error al registrar");
        }

        //prueba para buscar
        public static void findByIdTest()
        {
            int id = 1;
            DistritoDAL dal = new DistritoDAL();
            DistritoBO obj = dal.findById(id);
            if (obj != null && obj.coddis > 0)
            {
                Debug.WriteLine("Busqueda de Distrito");
                Debug.WriteLine($"Codigo: {obj.coddis} - Nombre: {obj.nomdis} - Estado: {obj.estdis}");
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba actualizar
        public static void updateTest()
        {
            DistritoDAL dal = new DistritoDAL();
            int id = 1;
            DistritoBO obj = new DistritoBO
            {
                coddis = 1,
                nomdis = "Prueba de Actualizacion de Distrito",
                estdis = true
            };
            bool resultado = dal.update(obj, id);
            Debug.WriteLine(resultado ? "Prueba de Actualizacion de Distrito Exitoso" : "Error al actualizar");
        }

        //prueba eliminar
        public static void deleteTest()
        {
            DistritoDAL dal = new DistritoDAL();
            int id = 1;
            bool resultado = dal.delete(id);
            Debug.WriteLine(resultado ? "Prueba de Eliminacion de Distrito Exitoso" : "Error al eliminar");
        }

        //prueba habilitar
        public static void enableTest()
        {
            DistritoDAL dal = new DistritoDAL();
            int id = 1;
            bool resultado = dal.enable(id);
            Debug.WriteLine(resultado ? "Prueba de Habilitacion de Distrito Exitoso" : "Error al habilitar");
        }
    }
}