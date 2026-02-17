namespace CozyComfortApp.Services
{
    public class CozyService
    {
     
        private static int _pendingManufactureRequests = 10; 

        public int GetPendingManufactureRequests()
        {
            return _pendingManufactureRequests;
        }

        public void CreateManufactureRequest(string productName, int quantity)
        {
            
            _pendingManufactureRequests++;
        }
    }
}