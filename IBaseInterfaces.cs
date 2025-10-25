namespace onlineF24learning
{
    // tiny interface - simple names, for student example
    /// <summary>
    /// Defines basic operations for all entities.
    /// </summary>
    public interface IBaseInterfaces
    {
        int Id { get; }
        string Name { get; set; }
        // simple display method, low-case name on purpose
        void displayinfo();
    }
}