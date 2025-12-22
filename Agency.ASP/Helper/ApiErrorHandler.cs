using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Net;
using System.Text.Json;

namespace Agency.ASP.Helper
{
    public static  class ApiErrorHandler
    {
        public static void HandleAndThrow(Exception ex, ILogger logger, string context)
        {
            logger.LogError(ex, "Erreur dans {Context}", context);

            if (ex is ApiException)
            {
                Console.WriteLine("ok");
                throw ex; // Laisse passer les exceptions ApiException sans modification
            }

            var (userMessage, statusCode) = ex switch
            {
                HttpRequestException httpEx => HandleHttpException(httpEx),
                TaskCanceledException => ("La requête a expiré. Le serveur met trop de temps à répondre.", 408),
                JsonException => ("Erreur de format des données reçues.", 400),
                _ => ("Une erreur inattendue s'est produite. Veuillez réessayer plus tard.", 500)
            };

            throw new ApiException(userMessage, ex.Message, statusCode);
        }

        private static (string Message, int? StatusCode) HandleHttpException(HttpRequestException httpEx)
        {
            if (!httpEx.StatusCode.HasValue)
                return ("Impossible de se connecter au serveur. Vérifiez votre connexion.", null);

            var message = httpEx.StatusCode.Value switch
            {
                HttpStatusCode.NotFound => "L'API est indisponible.",
                HttpStatusCode.Unauthorized => "Authentification requise.",
                HttpStatusCode.Forbidden => "Accès interdit.",
                HttpStatusCode.ServiceUnavailable => "Le service est temporairement indisponible.",
                HttpStatusCode.BadRequest => "Requête invalide.",
                _ => $"Erreur serveur : {(int)httpEx.StatusCode.Value}"
            };

            return (message, (int)httpEx.StatusCode.Value);
        }

        // Version alternative qui retourne directement l'erreur (sans lancer d'exception)
        public static (string ErrorMessage, string ViewName) Handle(Exception ex, ILogger logger, string context)
        {
            logger.LogError(ex, "Erreur dans {Context}", context);

            var errorMessage = ex switch
            {
                ApiException apiEx => apiEx.UserMessage,
                HttpRequestException httpEx => HandleHttpException(httpEx).Message,
                TaskCanceledException => "La requête a expiré. Le serveur met trop de temps à répondre.",
                JsonException => "Erreur de format des données reçues.",
                _ => "Une erreur inattendue s'est produite. Veuillez réessayer plus tard."
            };

            return (errorMessage, "Error");
        }
    }
}
