namespace LibraryAvtokombinat.Models
{
    public class RoutePoint
    {
        public int Id { get; set; }
        public int RouteId { get; set; }
        public string CityName { get; set; }
        public string PointName { get; set; }
        public string PointType { get; set; }
        public int SequenceNumber { get; set; }
    }
}
