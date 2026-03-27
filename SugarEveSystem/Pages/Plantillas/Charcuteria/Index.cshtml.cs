using SugarEveSystem.Data;
using SugarEveSystem.Services;

namespace SugarEveSystem.Pages.Plantillas.Charcuteria
{
    public class IndexModel : ServicePageModelBase
    {
        public override string Tipo => "Charcuteria";
        public override string Titulo => "Mesa de Charcuteria";
        public override string Descripcion => "Seleccion premium de quesos, carnes frias, frutas y complementos.";
        public override string Icono => "fas fa-cheese";

        public IndexModel(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env) 
            : base(context, pdfService, env) { }
    }
}
