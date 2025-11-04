using ekz.Context;
using ekz.Models;
using Microsoft.AspNetCore.Mvc;

namespace ekz.Controllers
{
    [Route("api/pccontroller")]
    [ApiExplorerSettings(GroupName = "v2")]
    public class pccontroller : Controller
    {
        ///<summary>
        ///Получение списка пк
        ///<summary>
        ///<response code = "200">Успешная операция</response>
        ///<response code = "400">Ошибка запроса</response>
        ///<response code = "401">Пользователь не авторизован</response>
        ///<response code = "500">Ошибка сервера</response>
        [HttpGet("ПОЛУЧИТЬ")]
        [ProducesResponseType(typeof(pc), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public ActionResult pcList()
        {
            try
            {
                IEnumerable<pc> pc = new pccontext().pc.OrderBy(x => x.booking).ToList();
                return Json(pc);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        //<summary>
        ///метод удаления пк
        ///<summary>
        ///<response code = "200">Успешная операция</response>
        ///<response code = "400">Ошибка запроса</response>
        ///<response code = "401">Пользователь не авторизован</response>
        ///<response code = "500">Ошибка сервера</response>
        [HttpDelete("УДАЛИТЬ")]
        [ProducesResponseType(typeof(pc), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public ActionResult Delete(string booking)
        {
            try
            {
                using (var context = new pccontext())
                {
                    var del = context.pc.FirstOrDefault(x => x.booking == booking);
                    if (del == null)
                    {
                        return StatusCode(400, "пк не найден");
                    }
                    context.pc.Remove(del);
                    context.SaveChanges();
                    return StatusCode(200, "пк успешно ликвидирован");

                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
