using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;  // ← AGREGAR AQUÍ
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace pe.com.muertelenta.ui.test
{
    public class OrdenDALTest
    {
        //prueba para obtener siguiente codigo
        public static void setCodeTest()
        {
            OrdenDAL dal = new OrdenDAL();
            int codigo = dal.setCode();
            Debug.WriteLine($"Siguiente Codigo de Orden: {codigo}");
        }

        //prueba para mostrar ordenes
        public static void findAllTest()
        {
            OrdenDAL dal = new OrdenDAL();
            List<OrdenBO> lista = dal.findAll();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista Completo de Ordenes");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.codord} - Fecha: {item.fechaord} - Cliente: {item.cliente.nomcli} - Total: {item.total}");
                }
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba para registrar orden
        public static void addTest()
        {
            OrdenDAL dal = new OrdenDAL();
            ClienteBO objcli = new ClienteBO();
            EmpleadoBO objemp = new EmpleadoBO();

            OrdenBO obj = new OrdenBO
            {
                fechaord = DateTime.Now,
                codcli = 1,
                codemp = 1,
                total = 100.00m,
                estord = true,
                cliente = objcli,
                empleado = objemp
            };
            bool resultado = dal.add(obj);
            Debug.WriteLine(resultado ? "Prueba de Registro de Orden Exitoso" : "Error al registrar");
        }

        //prueba para buscar
        public static void findByIdTest()
        {
            int id = 1;
            OrdenDAL dal = new OrdenDAL();
            OrdenBO obj = dal.findById(id);
            if (obj != null && obj.codord > 0)
            {
                Debug.WriteLine("Busqueda de Orden");
                Debug.WriteLine($"Codigo: {obj.codord} - Fecha: {obj.fechaord} - Total: {obj.total}");
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba actualizar
        public static void updateTest()
        {
            OrdenDAL dal = new OrdenDAL();
            ClienteBO objcli = new ClienteBO();
            EmpleadoBO objemp = new EmpleadoBO();

            int id = 1;
            OrdenBO obj = new OrdenBO
            {
                codord = 1,
                fechaord = DateTime.Now,
                codcli = 1,
                codemp = 1,
                total = 150.00m,
                estord = true,
                cliente = objcli,
                empleado = objemp
            };
            bool resultado = dal.update(obj, id);
            Debug.WriteLine(resultado ? "Prueba de Actualizacion de Orden Exitoso" : "Error al actualizar");
        }

        //prueba eliminar
        public static void deleteTest()
        {
            OrdenDAL dal = new OrdenDAL();
            int id = 1;
            bool resultado = dal.delete(id);
            Debug.WriteLine(resultado ? "Prueba de Eliminacion de Orden Exitoso" : "Error al eliminar");
        }

        //prueba habilitar
        public static void enableTest()
        {
            OrdenDAL dal = new OrdenDAL();
            int id = 1;
            bool resultado = dal.enable(id);
            Debug.WriteLine(resultado ? "Prueba de Habilitacion de Orden Exitoso" : "Error al habilitar");
        }
    }
}