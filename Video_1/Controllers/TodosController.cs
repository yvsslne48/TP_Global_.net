using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Video_1.Mappers;
using Video_1.Models;
using Video_1.Services;
using Video_1.ViewModels;
using Video_1.Filters;      //NEW
//l'tape de inverssion de dep 
    //1. travaille avec interface vide
    //2. tji classe dyalk w trdha t iplementer mn interface khawya
    //3. copie la fonction w t7tha f interface
    //4. tmchi controller w declarer ISessionmanager w tcrer un constricteur 
    //5. tmchi programme.cs w blassa dyal injection DEP nzidou : builder.Services.AddScoped<ISessionManagerService, SessionManagerService>();


namespace Video_1.Controllers
{
    // ces 3 lignes: application des filtres sur ce controller
    [ServiceFilter(typeof(AuthFilter))]           //  vérifie la session "login"
    [ServiceFilter(typeof(ThemeCookieFilter))]    //  gère le thème (dark/light)
    [ServiceFilter(typeof(LoggingFilter))]        //  log chaque action dans un fichier
    public class TodosController : Controller
    {
        ISessionManagerService session; //injection de DEP

        //hadi li lt7t hiya etape 4:
        public TodosController(ISessionManagerService session)
        {
            this.session = session;
        }

        // =======================
        //   INDEX : LISTE DES TODOS
        // =======================
        public IActionResult Index()
        {
            // njibou list mn session, ila null -> list khawya
            // hna kanst3mlo abstraction dyal ISessionManagerService bach ma n3amrouch controller b Json / HttpContext direct
            List<Todo>? list = session.Get<List<Todo>>("todos", HttpContext) ?? new List<Todo>();

            //List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.count = list.Count; //hadi zdnaha bach mandirou les point d'arret w nchoufou hta wach khdama f fonction whda khra

            // daba kanb3tou la liste kamla l view (Index.cshtml)
            return View(list);
        }

        // =======================
        //   ADD (GET) : FORMULAIRE
        // =======================
        public IActionResult Add() //fonction qui affiche le formulaire
        {
            return View();
        }

        // =======================
        //   ADD (POST) : TRAITEMENT FORM
        // =======================
        [HttpPost]
        //todo.Id = List.Any()? List.Max(t => t.Id) + 1 : 1; //pour un id auto incremente (ila zedna propriété Id)
        public IActionResult Add(TodoAddVM vm) //fonction qui Récuperer le formulaire
        {
            if (!ModelState.IsValid)
            {
                // ila validation ma m7abtch, n3awdou nrj3ou l form b nafs data
                return View(vm);
            }

            //traitement
            // daba ma bqina nshoufou HttpContext.Session directement, ghadi ndirou abstraction dyal session service
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext) ?? new List<Todo>();
            //declaration obj bach mayb9ach tal3 erreur lt7t

            //TodoMapper mapper = new TodoMapper();
            Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);

            list.Add(todo); // ajout dyal todo jdid

            //pour generer le form; pour faire le transport des donnees du front vers le back
            //--> stokcage dans le tableau ---> nouvelle responsabilité 

            //symfony --> class view model katssma (DTO) --> data tranfert object

            //enregistrement dans la session 
            //list --> string (Json)  na9sin 2 7wayj prob de communication et  maturiter y3ni y9dr yti7 en pagne  (algo 3ad khtar3tou)

            //code deplaceee
            //string chaine = JsonSerializer.Serialize(list);
            //HttpContext.Session.SetString("todos", chaine);

            //ISessionManagerService session hada hna rdinah global bach koulchi ykhdem bih;//injection de DEP

            //couplage faible - une classe X Doit etre capable d'utiliser une classe Y sans l'appeler, sans utiliser son nom
            session.add("todos", list, HttpContext); // hna service kaytchargé b serialisation + SetString

            //D = injection de dep + laison avec les abstraction
            return RedirectToAction(nameof(Index));
        }

        // =======================
        //   EDIT (GET) : AFFICHER FORM AVEC LES DONNÉES EXISTANTES
        // =======================
        [HttpGet]
        public IActionResult Edit(int index)
        {
            // n9raw liste mn session
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext) ?? new List<Todo>();

            // protection : ila index barra 3la range dyal list
            if (index < 0 || index >= list.Count)
                return NotFound();

            Todo todo = list[index];

            // mapping mn Todo ---> TodoEditVM (ViewModel)
            var vm = new TodoEditVM
            {
                Libelle = todo.Libelle,
                Description = todo.Description,
                DateLimite = todo.DateLimite,
                Statut = todo.Statut
            };

            // kan7etou index f ViewBag bach n3tih l view (hidden input)
            ViewBag.Index = index;

            return View(vm); // ghadi yftah Views/Todos/Edit.cshtml
        }

        // =======================
        //   EDIT (POST) : SAUVEGARDER MODIFICATIONS
        // =======================
        [HttpPost]
        public IActionResult Edit(int index, TodoEditVM vm)
        {
            if (!ModelState.IsValid)
            {
                // ila 3andna erreurs de validation, nraj3ou nafs view b nafs index
                ViewBag.Index = index;
                return View(vm);
            }

            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext) ?? new List<Todo>();

            if (index < 0 || index >= list.Count)
                return NotFound();

            // mise à jour de l'élément dans la liste
            Todo todo = list[index];
            todo.Libelle = vm.Libelle;
            todo.Description = vm.Description;
            todo.DateLimite = vm.DateLimite;
            todo.Statut = vm.Statut;

            // n3awdou nsjelo liste modifier f session
            session.add("todos", list, HttpContext);

            return RedirectToAction(nameof(Index));
        }

        // =======================
        //   DELETE (POST) : SUPPRIMER UN TODO
        // =======================
        [HttpPost]
        public IActionResult Delete(int index)
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext) ?? new List<Todo>();

            if (index < 0 || index >= list.Count)
                return NotFound();

            // suppression par index (List.RemoveAt)
            list.RemoveAt(index);

            // mise à jour de la session
            session.add("todos", list, HttpContext);

            return RedirectToAction(nameof(Index));
        }
    }
}
