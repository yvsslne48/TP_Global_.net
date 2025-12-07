using System.Collections.Generic;
using System.Text.Json;
using Video_1.Models;

namespace Video_1.Services
{
    public class SessionManagerService : ISessionManagerService //SessionManagerService khassou ykoun y impemonter mn Isession manager service
    {
        //INjection de dep IContextAccessor
        public void add(string key, object obj, HttpContext context)
        {
            string chaine = JsonSerializer.Serialize(obj);   //serialisation kadar hna 
            context.Session.SetString(key, chaine);      //hnaya kat3tina la chaine 

        }

        public T Get<T>(string key, HttpContext context)  //ila bghit list dyal les todos ndirou list<> ... mais hna bghina nkounou general T == type generique   (List<Todo>) blast T ca dep 3la lkhdma li baghi nta
        {
            return JsonSerializer.Deserialize<T>(context.Session.GetString(key) ?? "[]");  //han ykoun prob f lmra lwla la79ach la session khawya w ana kandir return ?? [] ila mal9t walou return tab khawi 
            //hna y9dr ykoun obj null
        } 

    }
}
