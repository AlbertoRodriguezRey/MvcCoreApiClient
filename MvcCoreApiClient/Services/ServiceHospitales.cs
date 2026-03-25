using MvcCoreApiClient.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace MvcCoreApiClient.Services
{
    public class ServiceHospitales
    {
        private string ApiUrl;
        //NECESITAMOS INDICAR EL TIPO DE DATO QUE VAMOS A LEER
        private MediaTypeWithQualityHeaderValue header;

        public ServiceHospitales(IConfiguration configuration)
        {
            this.ApiUrl = configuration.GetValue<string>("ApiUrls:ApiHospitales");
            this.header = new MediaTypeWithQualityHeaderValue("application/json");

        }

        public async Task<List<Hospital>> GetHospitalesAsync()
        {
            //SE UTILIZA LA CLASE HHTPCLIENT PARA REALIZAR LAS PETICIONES HTTP
            using (HttpClient client = new HttpClient())
            {
                string request = "api/hospitales";
                //INDICAMOS EL HOST
                client.BaseAddress = new Uri(this.ApiUrl);
                //INDICAMOS EL TIPO DE DATO QUE VAMOS A LEER
                //LIMPIAMOS LOS HEADERS POR NORMA
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                //REALIZAMOS LA PETICION Y CAPTURAMOS LA RESPUESTA
                HttpResponseMessage response = await client.GetAsync(request);
                //EN LA RESPUESTA TENEMOS LA CLAVE SI DESEAMOS
                //PERSONALIZAR EL MENSAJE DE ERROR

                if (response.IsSuccessStatusCode)
                {
                    //LEEMOS EL CONTENIDO DE LA RESPUESTA EN jsno
                    string json = await response.Content.ReadAsStringAsync();
                    //MEDIANTE NEWTOWNJSON DESERIALIZAMOS EL JSON A UNA LISTA DE HOSPITALES
                    List<Hospital> hospitales = JsonConvert.DeserializeObject<List<Hospital>>(json);
                    return hospitales;
                }
                else
                {
                    throw new Exception("Error al consumir la API: " + (int)response.StatusCode);
                }
            }
        }

        public async Task<Hospital> FindHospitalAsync(int idHospital)
        {
            using (HttpClient client = new HttpClient())
            {
                string request = "api/hospitales/" + idHospital;
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                HttpResponseMessage response = await client.GetAsync(request);

                if (response.IsSuccessStatusCode == true)
                {
                    //SI LAS PROPIEDADES DEL MODEL Y EL JSON
                    //SE LLAMAN IGUAL NO ES NECESARIO DECORAR CON [JsonProperty]
                    //Y TAMPOCO UTILIZAR JsonConvert
                    Hospital hospital = await response.Content.ReadAsAsync<Hospital>();
                    return hospital;
                }
                else
                {
                    throw new Exception("Error al consumir la API: " + (int)response.StatusCode);
                }
            }
        }
    }
}
