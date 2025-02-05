# def printSomething(name = "Dafault"):
#     print(f'Hello{name}')
#
# def sumNumber(a, b):
#     return a + b
#
# printSomething("Lord")
# printSomething("Dasha")

board = [[' ', ' ', ' '], [' ', ' ', ' '], [' ', ' ', ' ']]
player_x = 'X'
player_0 = '0'
def printBoard(board):
    print("    0   1   2  ")
    print("  -------------")
    for i in range(3):
        print(f"{i} | ", end="")
        for j in range(3):
            print(f"{board[i][j]} | ", end="")
        print("\n  -------------")

def checkWin(board, player):
    for i in range (3):
        if board[i][0] == player and board[i][1] == player and board[i][2] == player:
            return True
        if board[0][i] == player and board[1][i] == player and board[2][i] == player:
            return True
    if board[0][0] == player and board[1][1] == player and board[2][2] == player:
            return True
    if board[0][2] == player and board[1][1] == player and board[2][0] == player:
        return True
    return False

if __name__ == '__main__':
    player = player_x
    for i in range(9):
        printBoard(board)
        while True:
            row = int(input(f"Player {player},enter row (0-2)"))
            col = int(input(f"Player {player},enter col (0-2)"))
            if row < 0 or row > 2:
                print("Invalid input. Try again")
            else:
                if board[row][col] != ' ':
                    print("Invalid input. Try again")
                else:
                    board[row][col] = player
                    break
        if checkWin(board, player):
            printBoard(board)
            print(f"Player {player}, WIN!!")
            break

        if player == player_x:
            player = player_0
        else:
            player = player_x

    if not checkWin(board, player):
        printBoard(board)
        print(checkWin(board))