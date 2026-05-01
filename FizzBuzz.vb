'Around 3-4 hours to make
Module FizzBuzz
    Public Function CorrectAnswer(ByRef Num As Integer) As String
        Dim Fizz As Integer = 1
        Dim Buzz As Integer = 1
        Fizz = Num Mod 3
        Buzz = Num Mod 5
        If Fizz = 0 And Buzz = 0 Then
            Return "fizz buzz"
        ElseIf Fizz = 0 Then
            Return "fizz"
        ElseIf Buzz = 0 Then
            Return "buzz"
        Else
            Return Num.ToString()
        End If
    End Function


    Class GameData
        Private ActivePlayers As List(Of Player)
        Private PlayerLeaderboard As List(Of Player)
        Public Sub New()
            ActivePlayers = New List(Of Player)
            PlayerLeaderboard = New List(Of Player)
        End Sub

        Public Sub ActiveAddPlayer(Player As Player)
            ActivePlayers.Add(Player)
        End Sub
        Public Function ActivePlayerAmount() As Integer
            Return ActivePlayers.Count()
        End Function
        Public Function AccessPlayer(Index As Integer) As Player
            Return ActivePlayers(Index)
        End Function
        Public Sub RemoveActivePlayer(Player As Player)
            ActivePlayers.Remove(Player)
        End Sub
        Public Sub AddToLeaderboard(Player As Player)
            PlayerLeaderboard.Add(Player)
        End Sub
        Public Sub DisplayLeaderBoard()
            Dim BestPlayer As Player = ActivePlayers(0)
            For Each Player In PlayerLeaderboard
                Console.WriteLine($"Name :{Player.ToString().PadRight(12)}  | Score : {Player.TotalScore.ToString().PadRight(5)} | Lives : {Player.TotalLives.ToString().PadRight(2)}|")
            Next
            Console.WriteLine($"The best player and winner is {BestPlayer}!!")
        End Sub
    End Class



    Class Player
        Private Name As String
        Private Score As Integer
        Private Lives As Integer

        Public Sub New(Name As String)
            Me.Name = Name
            Score = 0
            Lives = 3
        End Sub

        Public Shared Function CreateNew()
            Console.Write("Enter Name : ")
            Dim Name As String = Console.ReadLine()
            Return New Player(Name)
        End Function
        Public Overrides Function ToString() As String
            Return Name
        End Function
        Public Sub AddToScore(Amount As Integer)
            Score += Amount
        End Sub
        Public Function TotalScore()
            Return Score
        End Function
        Public Function TotalLives()
            Return Lives
        End Function
        Public Sub RemoveLive()
            Lives -= 1
        End Sub
    End Class


    Sub InitializeGame(ByRef GameData As GameData)
        Dim CurrentPlayer As Player
        Dim PlayerListIndex = 0
        Dim CurrentNumber As Integer = 1
        Dim Input As String
        Dim Answer As String
        Do
            If PlayerListIndex = GameData.ActivePlayerAmount() Then
                PlayerListIndex = 0
            End If
            CurrentPlayer = GameData.AccessPlayer(PlayerListIndex)
            Answer = CorrectAnswer(CurrentNumber)
            Console.Write($"{CurrentPlayer.ToString().PadRight(12)} : {CurrentNumber.ToString().PadRight(5)} : ") : Input = Console.ReadLine()
            If Answer <> Input Then
                CurrentPlayer.RemoveLive()
                If CurrentPlayer.TotalLives() = 0 Then
                    Console.WriteLine($"{CurrentPlayer} is eliminated.")
                    CurrentPlayer.AddToScore(-1)
                    GameData.AddToLeaderboard(CurrentPlayer)
                    GameData.RemoveActivePlayer(CurrentPlayer)
                    PlayerListIndex -= 1
                Else
                    Console.WriteLine($"{CurrentPlayer} has lost a live. Current lives {CurrentPlayer.TotalLives}.")
                    CurrentPlayer.AddToScore(-1)
                End If
            ElseIf Answer = Input Then
                CurrentPlayer.AddToScore(1)
            End If
            PlayerListIndex += 1
            CurrentNumber += 1
        Loop Until GameData.ActivePlayerAmount() = 1
        CurrentPlayer = GameData.AccessPlayer(0)
        GameData.AddtoLeaderboard(CurrentPlayer)
        Console.WriteLine($"{CurrentPlayer} has won.")
    End Sub



    Sub Main()
        Dim GameData As New GameData
        Dim PlayerTotal As Integer
        Console.WriteLine("Hello welcome to fizz buzz. For each turn:")
        Console.WriteLine("If the number is divisible by 3, the player must input [fizz].")
        Console.WriteLine("If the number is divisible by 5, the player must input [buzz].")
        Console.WriteLine("If the number is divisible by both 3 and 5, the player must input [fizz buzz].")
        Console.WriteLine("Otherwise the player must input the number itself.")
        Console.WriteLine("You have 3 lives and if you are at 0 you are eliminated.")
        Console.WriteLine("For example the number is 3, if you type [3] instead of [fizz] then you lose a live.")
        Console.WriteLine("There is also a score system, so if you get a correct answer you get 1+ score, if you do not get it right then you lose -1.")
        Console.WriteLine("The leaderboard is displayed at the end.")
        Console.WriteLine("Enter to continue")
        Console.ReadLine()
        Do
            Console.Write("Choose the amount of players you want (minimum 2): ")
            Try
                PlayerTotal = Console.ReadLine()
            Catch ex As Exception
                PlayerTotal = 0
            End Try
            If PlayerTotal = 1 Or PlayerTotal < 1 Then
                Console.WriteLine("Not valid amount of players")
            End If
        Loop Until PlayerTotal > 1

        For ListNo = 1 To Integer.Parse(PlayerTotal)
            Dim NewPlayer As Player = Player.CreateNew()
            GameData.ActiveAddPlayer(NewPlayer)
        Next

        Console.WriteLine("Enter to Start game")
        Console.ReadLine()

        InitializeGame(GameData)

        Console.WriteLine()
        GameData.DisplayLeaderBoard()


        Console.WriteLine("End of Program")
        Console.ReadLine()
    End Sub

End Module
