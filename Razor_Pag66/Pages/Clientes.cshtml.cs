using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Razor_Pag66.Pages
{
    public class ClientesModel : PageModel
    {

        public List<string> ListaClientes { get; set; } = new List<string>();

        public void OnGet()
        {

            ListaClientes.Add("Carlos Mendoza");
            ListaClientes.Add("Ana Sofía Gómez");
            ListaClientes.Add("Juan Pablo Duarte");
            ListaClientes.Add("María Elena Rodríguez");
            ListaClientes.Add("Luis Fernando Pérez");
        }
    }
}