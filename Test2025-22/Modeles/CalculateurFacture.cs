using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test2025_22.Interfaces;

namespace Test2025_22.Modeles
{
    public class CalculateurFacture 
    {
        #region Proprietes
        private readonly IRemiseService _remiseService;
        #endregion
        #region Constructeurs
        public CalculateurFacture(IRemiseService remiseService)
        {
            _remiseService = remiseService;
        }
        #endregion
        #region Methodes
        public double CalculerTotal(string clientId, double montant)
        {
            double remise = _remiseService.GetRemiseClient(clientId);
            return montant - (montant * remise);
        }
        #endregion
    }
}
