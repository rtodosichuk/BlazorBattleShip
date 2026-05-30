namespace BlazorBattleship.Client.Model
{
    public class Ship
    {
        public ShipType ShipType { get; set; } = ShipType.AircraftCarrier;
        public ShipOrientation ShipOrientation { get; set; } = ShipOrientation.LeftRight;
        public bool IsSelected { get; set; } = false;
        public bool IsValid { get; set; } = true;
        public int Row { get; set; } = 0;
        public int Col { get; set; } = 0;
        public int Height { get; set; } = 50;
        public int Width => ShipType switch
        {
            ShipType.AircraftCarrier => 250,    // Aircraft Carrier (250px)
            ShipType.Battleship => 200,         // Battleship (200px)
            ShipType.Cruiser => 150,            // Cruiser (150px) 
            ShipType.Submarine => 150,          // Submarine (150px)
            ShipType.Destroyer => 100,          // Destroyer (100px)
            _ => 0
        };
        public int ShipSpaces => ShipType switch
        {
            ShipType.AircraftCarrier => 5,  // Aircraft Carrier (5)
            ShipType.Battleship => 4,       // Battleship (4)
            ShipType.Cruiser => 3,          // Cruiser (3)
            ShipType.Submarine => 3,        // Submarine (3)
            ShipType.Destroyer => 2,        // Destroyer (2)
            _ => 0
        };

        public string GetShipCode() => ShipType switch
        {
            ShipType.AircraftCarrier => "A", // Aircraft Carrier (5)
            ShipType.Battleship => "B",      // Battleship (4)
            ShipType.Cruiser => "C",         // Cruiser (3)
            ShipType.Submarine => "S",       // Submarine (3)
            ShipType.Destroyer => "D",       // Destroyer (2)
            _ => ""
        };

        public int GetSize() => ShipType switch
        {
            ShipType.AircraftCarrier => 5,  // Aircraft Carrier (5)
            ShipType.Battleship => 4,       // Battleship (4)
            ShipType.Cruiser => 3,          // Cruiser (3)
            ShipType.Submarine => 3,        // Submarine (3)
            ShipType.Destroyer => 2,        // Destroyer (2)
            _ => 0
        };

        public string GetShipImage()
        {
            string basePath = ShipType switch
            {
                ShipType.AircraftCarrier => "aircraftcarrier",
                ShipType.Battleship => "battleship",
                ShipType.Cruiser => "cruiser",
                ShipType.Submarine => "submarine",
                ShipType.Destroyer => "destroyer",
                _ => string.Empty
            };

            if (string.IsNullOrEmpty(basePath))
                return string.Empty;

            string suffix = IsSelected ? (IsValid ? "-s" : "-x") : "-w";
            return $"images/{basePath}{suffix}.svg";
        }

        public List<ShipPoint> GetShipPoints()
        {
            List<ShipPoint> shipPoints = [];
            for (int i = 0; i < ShipSpaces; i++)
            {
                if (ShipOrientation == ShipOrientation.LeftRight)
                {
                    shipPoints.Add(new ShipPoint(Row, Col + i));
                }
                else
                {
                    shipPoints.Add(new ShipPoint(Row + i, Col));
                }
            }
            return shipPoints;
        }
    }

    public enum ShipType
    {
        None,
        AircraftCarrier,
        Battleship,
        Cruiser,
        Submarine,
        Destroyer
    }

    public enum ShipOrientation
    {
        LeftRight,
        TopDown
    }

    public record ShipPoint(int Row, int Col);
}