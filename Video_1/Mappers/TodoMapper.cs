using Video_1.Models;
using Video_1.ViewModels;

namespace Video_1.Mappers
{
    public class TodoMapper
    {
                 //todo drnaha flwl 3la blan dyal stockage w mn moraha zdna hta mappage 3lach ??*
                 //car c'est pas la responssabiliter dyal controller
            //fonction f1 f l'enter takhd todoAddVM w f la sorti khasha t3tik object TODO
            // mapper kayakhd chi haja f enter w y3tik chi haja khra f sortie (le mappage netre les class)

        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)  //on a cree une copie bach tsjel wst todo
        {
            //Todo todo = new Todo();
            //todo.Libelle = vm.Libelle;
            //todo.Description = vm.Description;
            //todo.DateLimite = vm.DateLimite;
            //todo.Statut = vm.Statut;

            //return todo;
            return new Todo
            { //hadi jam3a koulchi hsen (fonction liniere)
                Libelle = vm.Libelle,
                Description = vm.Description,
                DateLimite = vm.DateLimite,
                Statut = vm.Statut,
            };
        }

            
    }
}
