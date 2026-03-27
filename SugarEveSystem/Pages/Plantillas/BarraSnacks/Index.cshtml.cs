using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.BarraSnacks
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Barra de Snacks";
        public override string Titulo => "Barra de Snacks Variados";
        public override string Descripcion => "Mesa con variedad de botanas saladas, papas y salsas.";
        public override string Icono => "fas fa-cookie";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
