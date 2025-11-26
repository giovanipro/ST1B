// (Não precisa herdar de ViewModelBase, pois é apenas um item de lista estático)

namespace ST1B.UI.Modules.People.Items
{
    public class PeopleTypeOption
    {
        public string people_type { get; set; } // Valor que será bound
        public string Description { get; set; } // Valor exibido
    }
}