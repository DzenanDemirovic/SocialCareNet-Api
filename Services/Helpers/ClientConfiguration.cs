
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public static class ClientConfiguration
    {
        public static string? FrontendUrl;
      //  public static string? ClientName;
        //public static string? SalutationInMail;
        public static string? ContactInformationInMail;
       // public static string? RegistrationIssueInformationInMail;
        // public static string? Team;
        //public static string? Footer;
       // public static Guid ClientCompanySeparateInstanceId;
        public static string SetClientInfo()

        {
            switch (FrontendUrl)
            {
                case "Test":
                  //  SalutationInMail = $"<p><a href='https://digital-vorsorgen.de/impressum/'>Impressum </a></p>"
                        //     + $"<p>Gravitas gGmbH, St.-Ägidius-Platz 4, 96129 Amlingstadt. E-Mail-Adresse: info@digital-vorsorgen.de</p>"
                         //    + $"<p>Hinweise zum Datenschutz finden Sie <a href='https://digital-vorsorgen.de/datenschutz/'>hier.</a></p>";
                   // ClientCompanySeparateInstanceId = Guid.Empty;
                   // ClientName = "CONSUL";
                  //  ContactInformationInMail = "<p>Sie haben Fragen oder benötigen Hilfe? Schildern Sie uns Ihr Anliegen gerne per E-Mail an <a href='mailto:info@derblaueschmetterling.de'> info@derblaueschmetterling.de</a>.</p>";
                  //  RegistrationIssueInformationInMail = "Wenn Sie Probleme mit der Registrierung haben, senden Sie uns bitte eine E-Mail mit einer Beschreibung des Problems an <a href='mailto:info@derblaueschmetterling.de'>info@derblaueschmetterling.de.</a>";

                  //  Team = "Team des blauen Schmetterlings";
                  //  Footer = "";
                    return "Socialcare net";

                default: return "La la";
            }
        }
    }
}
