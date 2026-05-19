namespace Pluralsight_ASPdotNET_2_SampleEmpty.Models
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> AllCategories { get; }
    }
}
