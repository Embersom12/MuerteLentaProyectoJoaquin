using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace pe.com.muertelenta.ui.test
{
    public class TipoDocumentoDALTest
    {
        //prueba para el mostrar todo
        public static void findAllTest()
        {
            TipoDocumentoDAL dal = new TipoDocumentoDAL();
            List<TipoDocumentoBO> lista = dal.findAll();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista Completo de Tipos de Documento");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.codtipd} - Nombre: {item.nomtipd} - Estado: {item.esttipd}");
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
            TipoDocumentoDAL dal = new TipoDocumentoDAL();
            List<TipoDocumentoBO> lista = dal.findAllCustom();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista de Tipos de Documento Habilitados");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.codtipd} - Nombre: {item.nomtipd} - Estado: {item.esttipd}");
                }
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba para registrar tipo de documento
        public static void addTest()
        {
            TipoDocumentoDAL dal = new TipoDocumentoDAL();
            TipoDocumentoBO obj = new TipoDocumentoBO
            {
                nomtipd = "Prueba de Registro de Tipo de Documento",
                esttipd = true
            };
            bool resultado = dal.add(obj);
            Debug.WriteLine(resultado ? "Prueba de Registro de Tipo de Documento Exitoso" : "Error al registrar");
        }

        //prueba para buscar
        public static void findByIdTest()
        {
            int id = 1;
            TipoDocumentoDAL dal = new TipoDocumentoDAL();
            TipoDocumentoBO obj = dal.findById(id);
            if (obj != null && obj.codtipd > 0)
            {
                Debug.WriteLine("Busqueda de Tipo de Documento");
                Debug.WriteLine($"Codigo: {obj.codtipd} - Nombre: {obj.nomtipd} - Estado: {obj.esttipd}");
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba actualizar
        public static void updateTest()
        {
            TipoDocumentoDAL dal = new TipoDocumentoDAL();
            int id = 1;
            TipoDocumentoBO obj = new TipoDocumentoBO
            {
                codtipd = 1,
                nomtipd = "Prueba de Actualizacion de Tipo de Documento",
                esttipd = true
            };
            bool resultado = dal.update(obj, id);
            Debug.WriteLine(resultado ? "Prueba de Actualizacion de Tipo de Documento Exitoso" : "Error al actualizar");
        }

        //prueba eliminar
        public static void deleteTest()
        {
            TipoDocumentoDAL dal = new TipoDocumentoDAL();
            int id = 1;
            bool resultado = dal.delete(id);
            Debug.WriteLine(resultado ? "Prueba de Eliminacion de Tipo de Documento Exitoso" : "Error al eliminar");
        }

        //prueba habilitar
        public static void enableTest()
        {
            TipoDocumentoDAL dal = new TipoDocumentoDAL();
            int id = 1;
            bool resultado = dal.enable(id);
            Debug.WriteLine(resultado ? "Prueba de Habilitacion de Tipo de Documento Exitoso" : "Error al habilitar");
        }
    }
}