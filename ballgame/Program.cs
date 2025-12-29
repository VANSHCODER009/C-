using static SplashKitSDK.SplashKit;
using static System.Convert;
const int RADIUS_PLAYER1 = 20;
int Player1x = 500;
int Player1y = 500;
int player1SPEED = 7;
int Player2x = 500;
int Player2y = 500;
int player2SPEED = 6;
WriteLine("=====WELCOME TO THE PING PONG BALL MADE BY VANSH GARG=====");
OpenWindow("It is a multiplayer game if there is collision then you are out", 1000, 1000);
while (!QuitRequested())
{
    ProcessEvents();
    ClearScreen(ColorBlue());
    FillRectangle(ColorGreen(), Player2x, Player2y, 60, 25);
    FillCircle(ColorYellow(), Player1x, Player1y, RADIUS_PLAYER1);
    RefreshScreen(80);

    if (KeyDown(KeyCode.RightKey))
    {
        Player1x += player1SPEED;
    }
    if (KeyDown(KeyCode.LeftKey))
    {
        Player1x -= player1SPEED;
    }
    if (!KeyDown(KeyCode.UpKey))
    {
        Player1y += player1SPEED;
    }
    if (!KeyDown(KeyCode.DownKey))
    {
        Player1y -= player1SPEED;
    }

    if (KeyDown(KeyCode.CKey))
    {
        Player2x += player2SPEED;
    }

    if (KeyDown(KeyCode.ZKey))
    {
        Player2x -= player2SPEED;
    }
    if (!KeyDown(KeyCode.SKey))
    {
        Player2y += player2SPEED;
    }
    if (!KeyDown(KeyCode.XKey))
    {
        Player2y -= player2SPEED;
    }
    if (Player1x > 1000)
    {
        Player1x = -20;
    }
    if (Player2x > 1000)
    {
        Player2x = -30;
    }
    if (Player1y > 1000)
    {
        Player1y = -17;
    }
    if (Player2y > 1000)
    {
        Player2y = -25;
    }
    if (Player1x < -20)
    {
        Player1x = 1000;
    }
    if (Player2x < -30)
    {
        Player2x = 1000;
    }
    if (Player1y < -17)
    {
        Player1y = 1000;
    }
    if (Player2y < -25)
    {
        Player2y = 1000;
    }
}
