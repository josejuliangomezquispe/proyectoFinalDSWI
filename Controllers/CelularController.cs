using ProyectoTecnologia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace ProyectoTecnologia.Controllers
{
    public class CelularController : Controller
    {
        public readonly IConfiguration _config;

        public CelularController(IConfiguration Iconfig)
        {
            _config = Iconfig;
        }

        public IActionResult Index()
        {
            return View();
        }

        IEnumerable<Celular> celulares()
        {
            List<Celular> cel = new List<Celular>();

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                SqlCommand cmd = new SqlCommand("sp_listar_celular", cn);
                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cel.Add(new Celular
                    {
                        Idcel = dr.GetInt32(0),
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
            return cel;

        }

        public async Task<IActionResult> ListadoCelular()
        {
            //retornamos hacia la vista...
            return View(await Task.Run(()=> celulares()));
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
        public async Task<IActionResult> Registrar(Celular model)
        {

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("ps_registrar_celular", cn);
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


            return RedirectToAction("ListadoCelular", "Celular");

        }   //fin del metodo registrar...

        [HttpGet]
        public IActionResult Edit(int id)
        {

            //instanciamos la respectiva clase...
            Celular cel = new Celular();

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {

                //invocamos al procedimiento almacenado buscar
                SqlCommand cmd = new SqlCommand("sp_buscar_celular @idcel", cn);

                //agregamos el parametro
                cmd.Parameters.AddWithValue("@idcel", id);

                //aperuramos la base de datos
                cn.Open();

                //recuperamos los valores de la BD y los almacenamos en las respectivas propiedades 
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    //aplicamos una condicion...
                    if (dr.Read())
                    {
                        cel.Idcel = Convert.ToInt32(dr["idcel"]);
                        cel.Nombre = (string)dr["nombre"];
                        cel.Descr = (string)dr["descr"];
                        cel.Idmar = (int)dr["idmar"];
                        cel.Precio = (decimal)dr["precio"];
                        cel.Idprv = (int)dr["idprv"];
                        cel.Stock = (int)dr["stock"];
                        cel.Color = (string)dr["color"];
                    }

                }   //fin del using...



            }   //fin del using...

            return View(cel);

        }   //fin del metodo edit...

        [HttpPost, ActionName("Edit")]
        public IActionResult Edit_Post(Celular Obcelular)
        {

            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                SqlCommand cmd = new SqlCommand("ps_actualizar_celular", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                
                cn.Open();
               
                cmd.Parameters.AddWithValue("@idcel", Obcelular.Idcel);
                cmd.Parameters.AddWithValue("@nom", Obcelular.Nombre);
                cmd.Parameters.AddWithValue("@descr", Obcelular.Descr);
                cmd.Parameters.AddWithValue("@idmar", Obcelular.Idmar);
                cmd.Parameters.AddWithValue("@precio", Obcelular.Precio);
                cmd.Parameters.AddWithValue("@idprov", Obcelular.Idprv);
                cmd.Parameters.AddWithValue("@stock", Obcelular.Stock);
                cmd.Parameters.AddWithValue("@color", Obcelular.Color);

                int c = cmd.ExecuteNonQuery();

            }   


            return RedirectToAction("ListadoCelular");
        }   

        [HttpGet, ActionName("Delete")]
        public IActionResult Delete(int id)
        {
            
            using (SqlConnection cn = new SqlConnection(_config["ConnectionStrings:cn"]))
            {
                SqlCommand cmd = new SqlCommand("sp_eliminar_celular", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                
                cn.Open();
                
                cmd.Parameters.AddWithValue("@idcel", id);
                
                int c = cmd.ExecuteNonQuery();
            }   
            
            return RedirectToAction("ListadoCelular");


        }
    }
}
