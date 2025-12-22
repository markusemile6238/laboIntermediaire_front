using Agency.ASP.Models;
using Agency.ASP.Models.ActivityModel;
using Agency.ASP.Models.Destination;
using Agency.ASP.Services.Activities;
using Agency.ASP.Services.Destination;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Agency.ASP.Controllers
{
    public class DestinationController : Controller
    {
        private readonly IDestinationService _destinationService;
        private readonly ILogger<DestinationController> _logger;

        public DestinationController(IDestinationService destinationService, ILogger<DestinationController> logger)
        {
            _destinationService = destinationService;
            _logger = logger;
        }



        // GET: DestinationController
        public async Task<ActionResult> Index()
        {
            try
            {

                var destinations = await _destinationService.GetDestinationListAsync();

                if (TempData["ErrorMessage"] != null) ViewData["ErrorMessage"] = TempData["ErrorMessage"];
                if (TempData["SuccessSuccess"] != null) ViewData["SuccessMessage"] = TempData["SuccessMessage"];
                if (TempData["WarningSuccess"] != null) ViewData["WarningMessage"] = TempData["WarningMessage"];

                var viewModel = new ModelDestinationListWithAdd
                {
                    Destinations = destinations,
                    NewDestination = new ModelDestinationCreate()
                };

                if (destinations == null || !destinations.Any())
                {
                    _logger.LogWarning("Aucune destination trouvée");
                    ViewData["MessageWarning"] = "Aucune destination disponible pour le moment.";
                    return View(viewModel);
                }

                _logger.LogInformation($"{destinations.Count} destinations récupérées avec succès");
                ViewData["MessageSuccess"] = "Destination charger";
                return View(viewModel);
            }
            catch (Exception ex)
            {
                //ApiErrorHandler.HandleAndThrow(ex, _logger,$"{ nameof(DestinationController)}.{nameof(Index)}");
                //throw;
                throw new Exception(ex.Message);
            }
        }



        // GET: DestinationController/Details/5
        public async Task<ActionResult> Details(int id)
        {

            try
            {

                var details = await _destinationService.GetDestinationDetailsAsync(id);

                if (details == null)
                {
                    _logger.LogWarning("Aucun détails trouvé trouvée");
                    ViewBag.Message = "Aucune détails disponible pour le moment.";
                    return View("Details", new ModelDestinationDetails());
                }
                

                _logger.LogInformation($"Les détails pour la destination {id} récupérées avec succès");
                return View(details);
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Erreur HTTP lors de l'appel à l'API");

                // Messages spécifiques selon le code d'erreur
                if (httpEx.StatusCode.HasValue)
                {
                    switch (httpEx.StatusCode.Value)
                    {
                        case System.Net.HttpStatusCode.NotFound:
                            ViewBag.ErrorMessage = "L'API des détails est indisponible.";
                            break;
                        case System.Net.HttpStatusCode.Unauthorized:
                            ViewBag.ErrorMessage = "Authentification requise pour accéder aux ddétails des destinations";
                            break;
                        case System.Net.HttpStatusCode.ServiceUnavailable:
                            ViewBag.ErrorMessage = "Le service est temporairement indisponible.";
                            break;
                        default:
                            ViewBag.ErrorMessage = $"Erreur serveur : {(int)httpEx.StatusCode.Value}";
                            break;
                    }
                }
                else
                {
                    ViewBag.ErrorMessage = "Impossible de se connecter au serveur. Vérifiez votre connexion.";
                }

                return View("Error");
            }
            catch (TaskCanceledException timeoutEx)
            {
                _logger.LogError(timeoutEx, "Timeout lors de l'appel à l'API");
                ViewBag.ErrorMessage = "La requête a expiré. Le serveur met trop de temps à répondre.";
                return View("Error");
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, "Erreur de désérialisation JSON");
                ViewBag.ErrorMessage = "Erreur de format des données reçues.";
                return View("Error");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue dans DestinationController.Index");
                ViewBag.ErrorMessage = "Une erreur inattendue s'est produite. Veuillez réessayer plus tard.";
                return View("Error");
            }
        }

        // GET: DestinationController/Create
        public ActionResult Create()
        {
            return View(nameof(Index));
        }

        // POST: DestinationController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult<ApiResponse>> Create(ModelDestinationCreate destination)
        {

                //var json = System.Text.Json.JsonSerializer.Serialize(destination);
                //_logger.LogError($"Envoi JSON: {json}");

            try
            {
                var res = await _destinationService.PostDestinationAsynch(destination);

                if (res == null)
                {
                    _logger.LogWarning("Pas de destination dans la requete");
                    TempData["MessageError"] = "Destionation manquante dans la requete";
                }

                if (res.Status != "Success" && res.Code != 200)
                {
                    _logger.LogWarning($"La création de la destination a échoué.\n{res.Code}\n{res.Status}\n{res.Message}");
                    TempData["MessageError"] = "La création de la destination a échoué";
                }
                _logger.LogWarning($"La création de la destination ç réussit");
                TempData["MessageSuccess"] = "Destination créer avec success !";



                return RedirectToAction("Index");


            }
            catch (Exception ex)
            {
                // ApiErrorHandler.HandleAndThrow(ex, _logger, $"{nameof(DestinationController)}.{nameof(Index)}");
                throw new Exception(ex.Message);
            }

        }

        // GET: DestinationController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: DestinationController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            return View();
        }

        // GET: DestinationController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: DestinationController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
