using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace pe.com.muertelenta.ui.test
{
    public class PlatoDALTest
    {
        //prueba para el mostrar todo
        public static void findAllTest()
        {
            PlatoDAL dal = new PlatoDAL();
            List<PlatoBO> lista = dal.findAll();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista Completo de Platos");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.codigo} - Nombre: {item.nombre} - Precio: {item.preplat} - Tipo: {item.tipoplato.nombre}");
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
            PlatoDAL dal = new PlatoDAL();
            List<PlatoBO> lista = dal.findAllCustom();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista de Platos Habilitados");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.codigo} - Nombre: {item.nombre} - Precio: {item.preplat} - Tipo: {item.tipoplato.nombre}");
                }
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba para registrar plato
        public static void addTest()
        {
            PlatoDAL dal = new PlatoDAL();
            TipoPlatoBO objtp = new TipoPlatoBO { codigo = 1 };
            RefrigerablePlatoBO objref = new RefrigerablePlatoBO { codigo = 1 };

            PlatoBO obj = new PlatoBO
            {
                nombre = "Prueba de Plato",
                descripcion = "Descripcion de prueba",
                preplat = 25.50m,
                cantidad = 10,
                fechaingreso = DateTime.Now,
                fechacaducidad = DateTime.Now.AddDays(30),
                estado = true,
                tipoplato = objtp,
                refrigerableplato = objref
            };
            bool resultado = dal.add(obj);
            Debug.WriteLine(resultado ? "Prueba de Registro de Plato Exitoso" : "Error al registrar");
        }

        //prueba para buscar
        public static void findByIdTest()
        {
            int id = 1;
            PlatoDAL dal = new PlatoDAL();
            PlatoBO obj = dal.findById(id);
            if (obj != null && obj.codigo > 0)
            {
                Debug.WriteLine("Busqueda de Plato");
                Debug.WriteLine($"Codigo: {obj.codigo} - Nombre: {obj.nombre} - Precio: {obj.preplat}");
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba actualizar
        public static void updateTest()
        {
            PlatoDAL dal = new PlatoDAL();
            TipoPlatoBO objtp = new TipoPlatoBO { codigo = 1 };
            RefrigerablePlatoBO objref = new RefrigerablePlatoBO { codigo = 1 };

            int id = 1;
            PlatoBO obj = new PlatoBO
            {
                codigo = 1,
                nombre = "Prueba de Actualizacion de Plato",
                descripcion = "Descripcion actualizada",
                preplat = 30.00m,
                cantidad = 15,
                fechaingreso = DateTime.Now,
                fechacaducidad = DateTime.Now.AddDays(30),
                estado = true,
                tipoplato = objtp,
                refrigerableplato = objref
            };
            bool resultado = dal.update(obj, id);
            Debug.WriteLine(resultado ? "Prueba de Actualizacion de Plato Exitoso" : "Error al actualizar");
        }

        //prueba eliminar
        public static void deleteTest()
        {
            PlatoDAL dal = new PlatoDAL();
            int id = 1;
            bool resultado = dal.delete(id);
            Debug.WriteLine(resultado ? "Prueba de Eliminacion de Plato Exitoso" : "Error al eliminar");
        }

        //prueba habilitar
        public static void enableTest()
        {
            PlatoDAL dal = new PlatoDAL();
            int id = 1;
            bool resultado = dal.enable(id);
            Debug.WriteLine(resultado ? "Prueba de Habilitacion de Plato Exitoso" : "Error al habilitar");
        }
    }
}