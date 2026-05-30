namespace Battleships.Game.Entities
{
    // Етапи матчу від старту до фінішу.
    public enum GameStage
    {
        NotStarted = 0,      // гра ще не запускалась
        ArrangingShips = 1,  // розстановка флоту
        Battle = 2,          // обмін пострілами
        Finished = 3         // є переможець
    }

    // Результат одного пострілу по клітинці.
    public enum ShotResult
    {
        Cancel = 0,  // повторний постріл у ту саму клітинку
        Miss = -1,   // промах
        Hit = 1,     // влучання, корабель ще цілий
        Killed = 2   // корабель знищено (позначаються сусідні клітинки)
    }

    // Орієнтація корабля на полі.
    public enum Direction
    {
        Horizontal,
        Vertical
    }
}
