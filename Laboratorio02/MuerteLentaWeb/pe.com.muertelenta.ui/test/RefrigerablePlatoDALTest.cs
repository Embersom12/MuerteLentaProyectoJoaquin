using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace pe.com.muertelenta.ui.test
{
    public class RefrigerablePlatoDALTest
    {
        //prueba para el mostrar todo
        public static void findAllTest()
        {
            RefrigerablePlatoDAL dal = new RefrigerablePlatoDAL();
            List<RefrigerablePlatoBO> lista = dal.findAll();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista Completo de Refrigerables de Plato");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.codigo} - Nombre: {item.nombre} - Estado: {item.estado}");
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
            RefrigerablePlatoDAL dal = new RefrigerablePlatoDAL();
            List<RefrigerablePlatoBO> lista = dal.findAllCustom();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista de Refrigerables de Plato Habilitados");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.codigo} - Nombre: {item.nombre} - Estado: {item.estado}");
                }
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba para registrar refrigerable de plato
        public static void addTest()
        {
            RefrigerablePlatoDAL dal = new RefrigerablePlatoDAL();
            RefrigerablePlatoBO obj = new RefrigerablePlatoBO
            {
                nombre = "Prueba de Registro de Refrigerable",
                estado = true
            };
            bool resultado = dal.add(obj);
            Debug.WriteLine(resultado ? "Prueba de Registro de Refrigerable Exitoso" : "Error al registrar");
        }

        //prueba para buscar
        public static void findByIdTest()
        {
            int id = 1;
            RefrigerablePlatoDAL dal = new RefrigerablePlatoDAL();
            RefrigerablePlatoBO obj = dal.findById(id);
            if (obj != null && obj.codigo > 0)
            {
                Debug.WriteLine("Busqueda de Refrigerables de Plato");
                Debug.WriteLine($"Codigo: {obj.codigo} - Nombre: {obj.nombre} - Estado: {obj.estado}");
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba actualizar
        public static void updateTest()
        {
            RefrigerablePlatoDAL dal = new RefrigerablePlatoDAL();
            int id = 1;
            RefrigerablePlatoBO obj = new RefrigerablePlatoBO
            {
                codigo = 1,
                nombre = "Prueba de Actualizacion de Refrigerable",
                estado = true
            };
            bool resultado = dal.update(obj, id);
            Debug.WriteLine(resultado ? "Prueba de Actualizacion de Refrigerable Exitoso" : "Error al actualizar");
        }

        //prueba eliminar
        public static void deleteTest()
        {
            RefrigerablePlatoDAL dal = new RefrigerablePlatoDAL();
            int id = 1;
            bool resultado = dal.delete(id);
            Debug.WriteLine(resultado ? "Prueba de Eliminacion de Refrigerable Exitoso" : "Error al eliminar");
        }

        //prueba habilitar
        public static void enableTest()
        {
            RefrigerablePlatoDAL dal = new RefrigerablePlatoDAL();
            int id = 1;
            bool resultado = dal.enable(id);
            Debug.WriteLine(resultado ? "Prueba de Habilitacion de Refrigerable Exitoso" : "Error al habilitar");
        }
    }
}