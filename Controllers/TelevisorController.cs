using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ProyectoTecnologia.Models;

namespace ProyectoTecnologia.Controllers
{
    public class TelevisorController : Controller
    {
        public readonly IConfiguration _config;

        public TelevisorController(IConfiguration Iconfig)
        {
            _config = Iconfig;
        }

        public IActionResult Index()
        {
            return View();
        }

        IEnumerable<Televisor> televisores()
        {
            List<Televisor> tel = new List<Televisor>();

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                SqlCommand cmd = new SqlCommand("sp_listar_televisor", cn);
                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    tel.Add(new Televisor
                    {
                        Idtel = dr.GetInt32(0),
                        Nombre = dr.GetString(1),
                        Descr = dr.GetString(2),
                        Nombremar = dr.GetString(3),
                        Precio = dr.GetDecimal(4),
                        Nombreprov = dr.GetString(5),
                        Stock = dr.GetInt32(6),
                        Color = dr.GetString(7),

                    });

                }
            }
            return tel;

        }

        public async Task<IActionResult> ListadoTelevisor()
        {
            //retornamos hacia la vista...
            return View(await Task.Run(() => televisores()));
        }

        IEnumerable<Marca> marcas()
        {
            List<Marca> mar = new List<Marca>();
            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("sp_listar_marca", cn);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    mar.Add(new Marca
                    {
                        Idmar = dr.GetInt32(0),
                        Nombremar = dr.GetString(1)

                    });
                }
            }
            return mar;
        }

        IEnumerable<Proveedor> proveedores()
        {
            List<Proveedor> mar = new List<Proveedor>();
            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("sp_listar_proveedor", cn);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    mar.Add(new Proveedor
                    {
                        Idprv = dr.GetInt32(0),
                        Nombreprov = dr.GetString(1)

                    });
                }
            }
            return mar;
        }

        [HttpGet]
        public async Task<IActionResult> Registrar()
        {
            ViewBag.Marcas = marcas();
            ViewBag.Proveedores = proveedores();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registrar(Televisor model)
        {

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("ps_registrar_televisor", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nom", model.Nombre);
                cmd.Parameters.AddWithValue("@descr", model.Descr);
                cmd.Parameters.AddWithValue("@idmar", model.Idmar);
                cmd.Parameters.AddWithValue("@precio", model.Precio);
                cmd.Parameters.AddWithValue("@idprov", model.Idprv);
                cmd.Parameters.AddWithValue("@stock", model.Stock);
                cmd.Parameters.AddWithValue("@color", model.Color);
                int c = cmd.ExecuteNonQuery();
            }   


            return RedirectToAction("ListadoTelevisor", "Televisor");

        }

        [HttpGet]
        public IActionResult Edit(int id)
        {

            //instanciamos la respectiva clase...
            Televisor tel = new Televisor();

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                SqlCommand cmd = new SqlCommand("sp_buscar_televisor @idtel", cn);
                cmd.Parameters.AddWithValue("@idtel", id);
                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        tel.Idtel = Convert.ToInt32(dr["idtel"]);
                        tel.Nombre = (string)dr["nombre"];
                        tel.Descr = (string)dr["descr"];
                        tel.Idmar = (int)dr["idmar"];
                        tel.Precio = (decimal)dr["precio"];
                        tel.Idprv = (int)dr["idprv"];
                        tel.Stock = (int)dr["stock"];
                        tel.Color = (string)dr["color"];
                    }

                } 

            }  

            return View(tel);

        }

        [HttpPost, ActionName("Edit")]
        public IActionResult Edit_Post(Televisor Obtelevisor)
        {

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                SqlCommand cmd = new SqlCommand("ps_actualizar_televisor", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cn.Open();

                cmd.Parameters.AddWithValue("@idtel", Obtelevisor.Idtel);
                cmd.Parameters.AddWithValue("@nom", Obtelevisor.Nombre);
                cmd.Parameters.AddWithValue("@descr", Obtelevisor.Descr);
                cmd.Parameters.AddWithValue("@idmar", Obtelevisor.Idmar);
                cmd.Parameters.AddWithValue("@precio", Obtelevisor.Precio);
                cmd.Parameters.AddWithValue("@idprov", Obtelevisor.Idprv);
                cmd.Parameters.AddWithValue("@stock", Obtelevisor.Stock);
                cmd.Parameters.AddWithValue("@color", Obtelevisor.Color);

                int c = cmd.ExecuteNonQuery();

            }


            return RedirectToAction("ListadoTelevisor");
        }

        [HttpGet, ActionName("Delete")]
        public IActionResult Delete(int id)
        {

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                SqlCommand cmd = new SqlCommand("sp_eliminar_televisor", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cn.Open();

                cmd.Parameters.AddWithValue("@idtel", id);

                int c = cmd.ExecuteNonQuery();
            }

            return RedirectToAction("ListadoTelevisor");


        }

    }
}
