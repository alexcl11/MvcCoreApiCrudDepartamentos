using Microsoft.Extensions.Diagnostics.HealthChecks;
using MvcCoreApiCrudDepartamentos.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace MvcCoreApiCrudDepartamentos.Services
{
    public class ServiceDepartamentos
    {
        private string ApiUrl;
        private MediaTypeWithQualityHeaderValue header;

        public ServiceDepartamentos(IConfiguration configuration)
        {
            this.ApiUrl = configuration.GetValue<string>("ApiUrls:ApiCrudDepartamentos");
            this.header = new MediaTypeWithQualityHeaderValue("application/json");
        }
        public async Task<T> CallApiAsync<T>(string request)
        {
            using(HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(header);

                HttpResponseMessage response = await client.GetAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    T data = await response.Content.ReadAsAsync<T>();
                    return data;
                }
                else
                {
                    return default(T);
                }
            }
        }
        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            string request = "api/departamentos";
            return await this.CallApiAsync<List<Departamento>>(request);
        }

        public async Task<Departamento> FindDepartamentoAsync(int id)
        {
            string request = "api/departamentos/"+id;
            return await this.CallApiAsync<Departamento>(request);
        }

        // LOS METODOS DE ACCION (POST, PUT, DELETE) TAMBIEN PUEDEN SER GENERICOS RECIBIENDO T
        // NORMALMENTE, SI SON PETICIONES POR URL NO SE SUELE HACER GENERICO

        public async Task CreateDepartamentoAsync(int id, string nombre, string localidad)
        {
            using( HttpClient client = new HttpClient())
            {
                string request = "api/departamentos";
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(header);
                // CREAMOS NUESTRO MODEL
                Departamento dept = new Departamento
                {
                    IdDepartamento = id,
                    Nombre = nombre,
                    Localidad = localidad
                };

                string json = JsonConvert.SerializeObject(dept);
                // PARA ENVIAR INFORMACION SE UTILIZA LA CLASE StringContent QUE INDICA LA INFORMACION, EL FORMATO
                // Y EL TIPO DE INFORMACION
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(request, content);

            }
            
        }

        public async Task DeleteDepartamentoAsync(int id)
        {
            using( HttpClient client = new HttpClient())
            {
                string request = "apit/departamentos/" + id;
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(header);
                HttpResponseMessage response = await client.DeleteAsync(request);
            }
        }

        public async Task UpdateDepartamentoAsync(int id, string nombre, string localidad)
        {
            

            using (HttpClient client = new HttpClient())
            {
                string request = "api/departamentos";
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(header);
                Departamento dept = new Departamento
                {
                    IdDepartamento = id,
                    Nombre = nombre,
                    Localidad = localidad
                };
                string json = JsonConvert.SerializeObject(dept);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PutAsync(request, content);
            }

        }
    }
}
