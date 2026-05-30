nextPlayersTurn = function () {
    setTimeout(function () {
        DotNet.invokeMethodAsync('BlazorBattleship.Client', 'TurnIsOver');
    }, 1000);
};

nextComputerTurn = function () {
    setTimeout(function () {
        DotNet.invokeMethodAsync('BlazorBattleship.Client', 'ComputerTurnIsOver');
    }, 1000);
}