open SimpleNeurons

type Player =
    | X
    | O

type FieldState =
    | Empty
    | Occupied of Player

type BoardState = {
    currentPlayer: Player
    fields: FieldState array2d
}

type GameState =
    | InProgress of BoardState
    | Finished of Player option

module TicTacToe =
    let createBoard () : BoardState = {
        currentPlayer = X
        fields = Array2D.create 3 3 Empty
    }

    let switchPlayer player =
        match player with
        | X -> O
        | O -> X

    let checkWin (board: BoardState) : bool =
        let checkLine (a: FieldState) (b: FieldState) (c: FieldState) =
            match a, b, c with
            | Occupied p1, Occupied p2, Occupied p3 when p1 = p2 && p2 = p3 -> true
            | _ -> false

        let rows = [| 0..2 |]
        let cols = [| 0..2 |]
        let diag1 = checkLine board.fields.[0, 0] board.fields.[1, 1] board.fields.[2, 2]
        let diag2 = checkLine board.fields.[0, 2] board.fields.[1, 1] board.fields.[2, 0]

        let rowWins =
            rows
            |> Array.exists (fun r -> checkLine board.fields.[r, 0] board.fields.[r, 1] board.fields.[r, 2])

        let colWins =
            cols
            |> Array.exists (fun c -> checkLine board.fields.[0, c] board.fields.[1, c] board.fields.[2, c])

        diag1 || diag2 || rowWins || colWins

    let checkDraw (board: BoardState) : bool =
        board.fields |> Seq.cast |> Seq.forall (fun state -> state <> Empty)

    let makeMove (board: BoardState) (row: int) (col: int) : GameState =
        if row < 0 || row >= 3 || col < 0 || col >= 3 then
            InProgress board // Invalid move, return unchanged board
        else
            match board.fields.[row, col] with
            | Empty ->
                let newFields = Array2D.copy board.fields
                newFields.[row, col] <- Occupied board.currentPlayer

                let prevPlayer = board.currentPlayer

                let newBoard = {
                    board with
                        fields = newFields
                        currentPlayer = switchPlayer board.currentPlayer
                }

                if checkWin newBoard then Finished(Some prevPlayer)
                else if checkDraw newBoard then Finished None
                else InProgress newBoard
            | Occupied _ -> InProgress board // Invalid move, return unchanged board

    let printBoard (board: BoardState) =
        let printField field =
            match field with
            | Empty -> "."
            | Occupied X -> "X"
            | Occupied O -> "O"

        for row in 0..2 do
            for col in 0..2 do
                printf "%s " (printField board.fields.[row, col])

            printfn ""

        printfn "Current Player: %A" board.currentPlayer

    let playGame () =
        let mutable gameState = InProgress(createBoard ())
        let mutable running = true

        while running do
            match gameState with
            | InProgress board ->
                printBoard board
                printfn "Enter your move (row and column): "
                let input = System.Console.ReadLine().Split(' ')

                if input.Length = 2 then
                    match System.Int32.TryParse(input.[0]), System.Int32.TryParse(input.[1]) with
                    | (true, row), (true, col) -> gameState <- makeMove board row col
                    | _ -> printfn "Invalid input. Please enter two integers."
                else
                    printfn "Invalid input. Please enter two integers."
            | Finished winner ->
                printBoard (
                    match winner with
                    | Some p -> {
                        createBoard () with
                            currentPlayer = p
                      }
                    | None -> createBoard ()
                )

                match winner with
                | Some p -> printfn "Player %A wins!" p
                | None -> printfn "It's a draw!"

                running <- false

    [<EntryPoint>]
    let main _ =
        printfn "Welcome to Tic Tac Toe!"
        playGame ()
        0
