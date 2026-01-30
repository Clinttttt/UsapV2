namespace Usap.Client.Helper
{
    public class ConnectedUser
    {
        public string anonymous_id { get; set; } = default!;
        public bool is_searching { get; set; } = false;
        public bool is_matched { get; set; } = false;
        public string? current_match_id { get; set; }
        public string connection_id { get; set; } = default!;
    }
}
