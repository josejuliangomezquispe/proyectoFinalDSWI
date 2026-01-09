using Microsoft.AspNetCore.Mvc;
using ProyectoTecnologia.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace ProyectoTecnologia.Controllers
{
    public class MarcaController : Controller
    {
        public readonly IConfiguration _config;
        public MarcaController(IConfiguration Iconfig)
        {
            _config = Iconfig;
        }

        public IActionResult Index()
        {
            return View();
        }

        IEnumerable<Marca> marcas()
        {
            List<Marca> mar = new List<Marca>();

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                SqlCommand cmd = new SqlCommand("sp_listar_marca", cn);
                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    mar.Add(new Marca
                    {
                        Idmar = dr.GetInt32(0),
                        Nombremar = dr.GetString(1),

                    });

                }
            }
            return mar;

        }

        public async Task<IActionResult> ListadoMarca()
        {
            //retornamos hacia la vista...
            return View(await Task.Run(() => marcas()));
        }

    }
}
