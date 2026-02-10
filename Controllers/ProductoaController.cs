using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using VeterinariaAppWeb.Models;

namespace VeterinariaAppWeb.Controllers
{
    public class ProductoaController : Controller
    {
        private readonly string cadenaConexion = "server=localhost; database =veterinaria;user id=sa; password=sqladmin; TrustServerCertificate = true";
        
        public IActionResult Index()
        {
            var listado = obtenerProducto();
            return View(listado);

        }
        
        #region . Metodos privados .
        private List<Producto> obtenerProducto()
        {
            var listado = new List<Producto>();
            using (var conexion = new SqlConnection(cadenaConexion))
            { 
                conexion.Open();
            
            }

                return listado;

        }
        #endregion
    

    }
}
