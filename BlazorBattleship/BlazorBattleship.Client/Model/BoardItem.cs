namespace BlazorBattleship.Client.Model
{
    public class BoardItem
    {
        public ShipType ShipType { get; set; } = ShipType.None;
        public MoveStatus Status { get; set; } = MoveStatus.None;

        public int ShipSpaces => ShipType switch
        {
            ShipType.AircraftCarrier => 5,  // Aircraft Carrier (5)
            ShipType.Battleship => 4,       // Battleship (4)
            ShipType.Cruiser => 3,          // Cruiser (3)
            ShipType.Submarine => 3,        // Submarine (3)
            ShipType.Destroyer => 2,        // Destroyer (2)
            _ => 0
        };
    }

    public enum MoveStatus
    {
        None,
        Miss,
        Hit,
        Sunk
    }
}
