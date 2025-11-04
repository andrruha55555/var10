using Microsoft.AspNetCore.Mvc;
using ekz.Context;
using ekz.Models;
namespace ekz.Controllers
{
    [Route("api/clientscontroller")]
    [ApiExplorerSettings(GroupName ="v1")]
    public class clientscontroller : Controller
    {
        ///<summary>
        ///Получение списка клиентов
        ///<summary>
        ///<response code = "200">Успешная операция</response>
        ///<response code = "400">Ошибка запроса</response>
        ///<response code = "401">Пользователь не авторизован</response>
        ///<response code = "500">Ошибка сервера</response>
        [HttpGet("ПОЛУЧИТЬ")]
        [ProducesResponseType(typeof(clients), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public ActionResult clientsList()
        {
            try
            {
                IEnumerable<clients> clients = new clientscontext().clients.OrderBy(x => x.fio).ToList();
                return Json(clients);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        //<summary>
        ///метод удаления клиентов
        ///<summary>
        ///<response code = "200">Успешная операция</response>
        ///<response code = "400">Ошибка запроса</response>
        ///<response code = "401">Пользователь не авторизован</response>
        ///<response code = "500">Ошибка сервера</response>
        [HttpDelete("УДАЛИТЬ")]
        [ProducesResponseType(typeof(clients), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public ActionResult Delete(string fio)
        {
            try
            {
                using (var context = new clientscontext())
                {
                    var del = context.clients.FirstOrDefault(x => x.fio == fio);
                    if (del == null)
                    {
                        return StatusCode(400, "клиент не найден");
                    }
                    context.clients.Remove(del);
                    context.SaveChanges();
                    return StatusCode(200, "клиент успешно ликвидирован");

                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
