using Moq;
using Test2025_22.Interfaces;
using Test2025_22.Modeles;

namespace Test_2O25_22
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void CalculerTotal_AvecRemiseDe10pourcent()
        {
            // 🔹 Étape 1 : Créer un mock du service
            var mockRemise = new Mock<IRemiseService>();

            // 🔹 Étape 2 : Configurer le mock
            mockRemise.Setup(r => r.GetRemiseClient("client123")).Returns(0.10);

            // 🔹 Étape 3 : Injecter le mock dans la classe testée
            var calc = new CalculateurFacture(mockRemise.Object);

            // 🔹 Étape 4 : Appeler la méthode à tester
            double total = calc.CalculerTotal("client123", 200);

            // 🔹 Étape 5 : Vérifier le résultat
            Assert.AreEqual(180, total);

            // 🔹 Étape 6 : Vérifier que le mock a bien été utilisé
            mockRemise.Verify(r => r.GetRemiseClient("client123"),
                Times.Once);

        }
        [TestMethod]
        public void Appel_Service_Exact_UneFois()
        {
            var mock = new Mock<IRemiseService>();
            mock.Setup(s => s.GetRemiseClient("c1")).Returns(0.2);

            var calc = new CalculateurFactureV2(mock.Object);
            var total = calc.CalculerTotal("c1", 100);

            Assert.AreEqual(80, total);
            mock.Verify(s => s.GetRemiseClient("c1"), Times.Once);
        }

        [TestMethod]
        public void Montant_Invalide_Lance_ArgumentException()
        {
            var mock = new Mock<IRemiseService>();
            mock.Setup(s => s.GetRemiseClient("c1")).Returns(0.2);

            var calc = new CalculateurFactureV2(mock.Object);

            Assert.ThrowsException<ArgumentException>(() => calc.CalculerTotal("c1", 0));

            mock.Verify(s => s.GetRemiseClient("c1"), Times.Once);
        }


        [TestMethod]

        public void Calcul_SansRemise()
        {
            var prix = new Mock<IPrixService>();
            var remise = new Mock<IRemiseService>();

            prix.Setup(p => p.GetPrixTtc("A")).Returns(50m);
            prix.Setup(p => p.GetPrixTtc("B")).Returns(100m);

            remise.Setup(x => x.GetRemiseClient("c1")).Returns(0.0);

            var panier = new PanierService(prix.Object, remise.Object);

            var total = panier.CalculerTotal("c1", 
                new[] { ("A", 2), ("B", 1) });

            Assert.AreEqual(200m, total);

        }
    }
}