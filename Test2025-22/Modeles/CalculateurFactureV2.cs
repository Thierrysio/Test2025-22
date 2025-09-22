using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test2025_22.Interfaces;

namespace Test2025_22.Modeles
{
    public class CalculateurFactureV2
    {
        private readonly IRemiseService _remise;
        public CalculateurFactureV2(IRemiseService remise) => _remise = remise;

        public double CalculerTotal(string clientId, double montant)
        {
            if (montant <= 0) throw new ArgumentException("Montant invalide", nameof(montant));
            var r = _remise.GetRemiseClient(clientId);
            return montant - montant * r;
        }
    }
}
