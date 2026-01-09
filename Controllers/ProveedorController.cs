using Microsoft.AspNetCore.Mvc;
using ProyectoTecnologia.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace ProyectoTecnologia.Controllers
{
    public class ProveedorController : Controller
    {
        public readonly IConfiguration _config;

        public ProveedorController(IConfiguration Iconfig)
        {
            _config = Iconfig;
        }

        public IActionResult Index()
        {
            return View();
        }

        IEnumerable<Proveedor> proveedores()
        {
            List<Proveedor> prv = new List<Proveedor>();

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                SqlCommand cmd = new SqlCommand("sp_listar_proveedor", cn);
                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    prv.Add(new Proveedor
                    {
                        Idprv = dr.GetInt32(0),
                        Nombreprov = dr.GetString(1),

                    });

                }
            }
            return prv;

        }

        public async Task<IActionResult> ListadoProveedor()
        {
            //retornamos hacia la vista...
            return View(await Task.Run(() => proveedores()));
        }
    }
}
