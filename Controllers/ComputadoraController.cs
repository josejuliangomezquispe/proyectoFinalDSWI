using Microsoft.AspNetCore.Mvc;
using ProyectoTecnologia.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace ProyectoTecnologia.Controllers
{
    public class ComputadoraController : Controller
    {
        public readonly IConfiguration _config;

        public ComputadoraController(IConfiguration Iconfig)
        {
            _config = Iconfig;
        }

        public IActionResult Index()
        {
            return View();
        }

        IEnumerable<Computadora> computadoras()
        {
            List<Computadora> com = new List<Computadora>();

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                SqlCommand cmd = new SqlCommand("sp_listar_computadora", cn);
                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    com.Add(new Computadora
                    {
                        Idcom = dr.GetInt32(0),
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
            return com;

        }

        public async Task<IActionResult> ListadoComputadora()
        {
            //retornamos hacia la vista...
            return View(await Task.Run(() => computadoras()));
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
        public async Task<IActionResult> Registrar(Computadora model)
        {

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("ps_registrar_computadora", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                //agregamos los parametros...
                cmd.Parameters.AddWithValue("@nom", model.Nombre);
                cmd.Parameters.AddWithValue("@descr", model.Descr);
                cmd.Parameters.AddWithValue("@idmar", model.Idmar);
                cmd.Parameters.AddWithValue("@precio", model.Precio);
                cmd.Parameters.AddWithValue("@idprov", model.Idprv);
                cmd.Parameters.AddWithValue("@stock", model.Stock);
                cmd.Parameters.AddWithValue("@color", model.Color);
                //realizamos la ejecucion...
                int c = cmd.ExecuteNonQuery();
            }   //fin del using...


            return RedirectToAction("ListadoComputadora", "Computadora");

        }   //fin del metodo registrar...

        [HttpGet]
        public IActionResult Edit(int id)
        {

            //instanciamos la respectiva clase...
            Computadora com = new Computadora();

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {

                //invocamos al procedimiento almacenado buscar
                SqlCommand cmd = new SqlCommand("sp_buscar_computadora @idcom", cn);

                //agregamos el parametro
                cmd.Parameters.AddWithValue("@idcom", id);

                //aperuramos la base de datos
                cn.Open();

                //recuperamos los valores de la BD y los almacenamos en las respectivas propiedades 
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    //aplicamos una condicion...
                    if (dr.Read())
                    {
                        com.Idcom = Convert.ToInt32(dr["idcom"]);
                        com.Nombre = (string)dr["nombre"];
                        com.Descr = (string)dr["descr"];
                        com.Idmar = (int)dr["idmar"];
                        com.Precio = (decimal)dr["precio"];
                        com.Idprv = (int)dr["idprv"];
                        com.Stock = (int)dr["stock"];
                        com.Color = (string)dr["color"];
                    }

                }   //fin del using...
            }   //fin del using...

            return View(com);

        }   //fin del metodo edit...

        [HttpPost, ActionName("Edit")]
        public IActionResult Edit_Post(Computadora Obcomputadora)
        {

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                SqlCommand cmd = new SqlCommand("ps_actualizar_computadora", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cn.Open();

                cmd.Parameters.AddWithValue("@idcom", Obcomputadora.Idcom);
                cmd.Parameters.AddWithValue("@nom", Obcomputadora.Nombre);
                cmd.Parameters.AddWithValue("@descr", Obcomputadora.Descr);
                cmd.Parameters.AddWithValue("@idmar", Obcomputadora.Idmar);
                cmd.Parameters.AddWithValue("@precio", Obcomputadora.Precio);
                cmd.Parameters.AddWithValue("@idprov", Obcomputadora.Idprv);
                cmd.Parameters.AddWithValue("@stock", Obcomputadora.Stock);
                cmd.Parameters.AddWithValue("@color", Obcomputadora.Color);

                int c = cmd.ExecuteNonQuery();

            }
            return RedirectToAction("ListadoComputadora");
        }

        [HttpGet, ActionName("Delete")]
        public IActionResult Delete(int id)
        {

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                SqlCommand cmd = new SqlCommand("sp_eliminar_computadora", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cn.Open();

                cmd.Parameters.AddWithValue("@idcom", id);

                int c = cmd.ExecuteNonQuery();
            }

            return RedirectToAction("ListadoComputadora");


        }
    }
}
