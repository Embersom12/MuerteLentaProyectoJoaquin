using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace pe.com.muertelenta.ui.test
{
    public class DetalleOrdenDALTest
    {
        //prueba para obtener siguiente codigo
        public static void setCodeTest()
        {
            DetalleOrdenDAL dal = new DetalleOrdenDAL();
            int codigo = dal.setCode();
            Debug.WriteLine($"Siguiente Codigo de Detalle Orden: {codigo}");
        }

        //prueba para mostrar detalles de orden
        public static void findAllTest()
        {
            DetalleOrdenDAL dal = new DetalleOrdenDAL();
            List<DetalleOrdenBO> lista = dal.findAll();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista Completo de Detalles de Orden");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.coddetord} - Orden: {item.codord} - Plato: {item.plato.nombre} - Cantidad: {item.cantidad} - Precio: {item.precio}");
                }
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba para registrar detalle de orden
        public static void addTest()
        {
            DetalleOrdenDAL dal = new DetalleOrdenDAL();
            OrdenBO objord = new OrdenBO();
            PlatoBO objplat = new PlatoBO();

            DetalleOrdenBO obj = new DetalleOrdenBO
            {
                codord = 1,
                codplat = 1,
                cantidad = 2,
                precio = 25.50m,
                orden = objord,
                plato = objplat
            };
            bool resultado = dal.add(obj);
            Debug.WriteLine(resultado ? "Prueba de Registro de Detalle Orden Exitoso" : "Error al registrar");
        }

        //prueba para buscar
        public static void findByIdTest()
        {
            int id = 1;
            DetalleOrdenDAL dal = new DetalleOrdenDAL();
            DetalleOrdenBO obj = dal.findById(id);
            if (obj != null && obj.coddetord > 0)
            {
                Debug.WriteLine("Busqueda de Detalle de Orden");
                Debug.WriteLine($"Codigo: {obj.coddetord} - Orden: {obj.codord} - Cantidad: {obj.cantidad}");
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba actualizar
        public static void updateTest()
        {
            DetalleOrdenDAL dal = new DetalleOrdenDAL();
            OrdenBO objord = new OrdenBO();
            PlatoBO objplat = new PlatoBO();

            int id = 1;
            DetalleOrdenBO obj = new DetalleOrdenBO
            {
                coddetord = 1,
                codord = 1,
                codplat = 1,
                cantidad = 3,
                precio = 30.00m,
                orden = objord,
                plato = objplat
            };
            bool resultado = dal.update(obj, id);
            Debug.WriteLine(resultado ? "Prueba de Actualizacion de Detalle Orden Exitoso" : "Error al actualizar");
        }

        //prueba eliminar
        public static void deleteTest()
        {
            DetalleOrdenDAL dal = new DetalleOrdenDAL();
            int id = 1;
            bool resultado = dal.delete(id);
            Debug.WriteLine(resultado ? "Prueba de Eliminacion de Detalle Orden Exitoso" : "Error al eliminar");
        }
    }
}