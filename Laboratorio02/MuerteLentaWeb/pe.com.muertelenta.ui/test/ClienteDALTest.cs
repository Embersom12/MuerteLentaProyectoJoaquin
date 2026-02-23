using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace pe.com.muertelenta.ui.test
{
    public class ClienteDALTest
    {
        //prueba para mostrar clientes
        public static void findAllTest()
        {
            ClienteDAL dal = new ClienteDAL();
            List<ClienteBO> lista = dal.findAll();

            if (lista != null && lista.Count > 0)
            {
                Debug.WriteLine("Lista Completo de Clientes");
                foreach (var item in lista)
                {
                    Debug.WriteLine($"Codigo: {item.codcli} - Nombre: {item.nomcli} {item.apepcli} - Distrito: {item.distrito.nomdis}");
                }
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba para registrar cliente
        public static void addTest()
        {
            ClienteDAL dal = new ClienteDAL();
            DistritoBO objdis = new DistritoBO { coddis = 1 };
            SexoBO objsex = new SexoBO { codsex = 1 };
            TipoDocumentoBO objtp = new TipoDocumentoBO { codtipd = 1 };

            ClienteBO obj = new ClienteBO
            {
                nomcli = "Juan",
                apepcli = "Prueba",
                apemcli = "Test",
                numdoc = "12345678",
                feccli = DateTime.Now,
                dircli = "Calle Test 123",
                telcli = "987654321",
                celcli = "999888777",
                corcli = "test@example.com",
                estcli = true,
                distrito = objdis,
                sexo = objsex,
                tipoDocumento = objtp
            };
            bool resultado = dal.add(obj);
            Debug.WriteLine(resultado ? "Prueba de Registro de Cliente Exitoso" : "Error al registrar");
        }

        //prueba para buscar
        public static void findByIdTest()
        {
            int id = 1;
            ClienteDAL dal = new ClienteDAL();
            ClienteBO obj = dal.findById(id);
            if (obj != null && obj.codcli > 0)
            {
                Debug.WriteLine("Busqueda de Cliente");
                Debug.WriteLine($"Codigo: {obj.codcli} - Nombre: {obj.nomcli} {obj.apepcli}");
            }
            else
            {
                Debug.WriteLine("No se encontraron datos o hubo un error");
            }
        }

        //prueba actualizar
        public static void updateTest()
        {
            ClienteDAL dal = new ClienteDAL();
            DistritoBO objdis = new DistritoBO { coddis = 1 };
            SexoBO objsex = new SexoBO { codsex = 1 };
            TipoDocumentoBO objtp = new TipoDocumentoBO { codtipd = 1 };

            int id = 1;
            ClienteBO obj = new ClienteBO
            {
                codcli = 1,
                nomcli = "Juan",
                apepcli = "Actualizado",
                apemcli = "Test",
                numdoc = "12345678",
                feccli = DateTime.Now,
                dircli = "Calle Actualizada 456",
                telcli = "987654321",
                celcli = "999888777",
                corcli = "test@example.com",
                estcli = true,
                distrito = objdis,
                sexo = objsex,
                tipoDocumento = objtp
            };
            bool resultado = dal.update(obj, id);
            Debug.WriteLine(resultado ? "Prueba de Actualizacion de Cliente Exitoso" : "Error al actualizar");
        }

        //prueba eliminar
        public static void deleteTest()
        {
            ClienteDAL dal = new ClienteDAL();
            int id = 1;
            bool resultado = dal.delete(id);
            Debug.WriteLine(resultado ? "Prueba de Eliminacion de Cliente Exitoso" : "Error al eliminar");
        }

        //prueba habilitar
        public static void enableTest()
        {
            ClienteDAL dal = new ClienteDAL();
            int id = 1;
            bool resultado = dal.enable(id);
            Debug.WriteLine(resultado ? "Prueba de Habilitacion de Cliente Exitoso" : "Error al habilitar");
        }
    }
}