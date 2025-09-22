using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test2025_22.Interfaces;

namespace Test2025_22.Modeles
{
    public class PanierService
    {
        private readonly IPrixService _prix;
        private readonly IRemiseService _remise;
        public PanierService(IPrixService prix, IRemiseService remise)
        {
            _prix = prix; _remise = remise;
        }

        public decimal CalculerTotal(string clientId, (string sku, int qty)[] lignes)
        {
            if (lignes is null || lignes.Length == 0) return 0m;
            decimal brut = 0m;
            foreach (var l in lignes)
            {
                if (l.qty <= 0) throw new ArgumentException("qty");
                brut += _prix.GetPrixTtc(l.sku) * l.qty;
            }
            var r = (decimal)_remise.GetRemiseClient(clientId); // cast double->decimal
            return decimal.Round(brut * (1 - r), 2);
        }

    }
}
