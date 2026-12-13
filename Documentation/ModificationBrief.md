# MonoGame Breakout Modification

## Modification description

The starter board used two-hit bricks. The modified board mixes two-hit bricks with three-hit bricks along the upper row. Violet means three hits remain, cyan means two, and orange means one. The stronger bricks take longer to clear, and the color shows how much damage each brick has taken. Each destroyed brick awards one point.

## Structural changes

Game1 registers the ball, paddle, block manager, score manager, and input handler as MonoGame components. The existing PaddleController still reads the arrow keys through the input handler. Block tracks remaining hits, and MonogameBlock holds the brick's bounds and display color. BlockManager builds the board, draws bricks in one batch, and reports when every brick has broken. It still uses the ball for collision checks and reports points to ScoreManager.

## State changes and bug fixes

Game1 tracks playing, won, and lost states. Clearing every brick wins the round. Missing the paddle costs one of three lives. Losing all three ends the round. The end screen freezes play and shows the final score. R resets the board, score, lives, and ball placement.

The starter paddle automatically followed the ball, and its bounce could send the ball in an unexpected direction. The paddle now follows player input, stays within the window, and launches the ball upward based on the point of contact. Brick collisions use the ball's previous position to choose whether to reverse horizontal or vertical motion. The ball is moved out of the brick at impact so one overlap cannot repeatedly damage it. Wall collisions clamp the ball back inside the window.

## Maintainability

Each brick tracks how many hits it has left, and Game1 tracks whether the round is still going, won, or lost. The block manager resets the same board when you restart. The score manager uses the starter’s shared counters, so it assumes only one game is running at a time. The project uses the same MonoGame packages as the starter.

## Run and check

Open BreakoutBoring.sln on Windows in Visual Studio. Use Left and Right to move, Up to launch, R to restart after a result, and Escape to quit. Check that a violet brick survives two hits, that a brick earns one point only when destroyed, and that both end states allow a fresh round.
