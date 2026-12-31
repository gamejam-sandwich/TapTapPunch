// Skeleton script for a basic left/right tap-and-dodge prototype

public class TapPrototypeSkeleton
{
    // --- DATA / TYPES TO DEFINE ---
    // Define an enum or simple struct/class for a prompt, e.g.:
    // - Lane: Left or Right
    // - ActionType: Attack or Dodge (or whatever your first test needs)

    // --- STATE VARIABLES ---
    // Track player health and opponent/bag health (e.g., max and current values)
    // Track current combo count (and optionally best combo)
    // Track whether the round is active or finished (win/lose)
    // Track a list or queue of upcoming prompts
    // Optional for later: track a timer if prompts advance automatically or have a dodge window

    // --- UNITY LIFECYCLE / SETUP ---
    // On start:
    //   1. Reset health, combo, and round state
    //   2. Populate the initial queue/list of prompts
    //   3. Refresh all UI elements (health bars/text, combo text, prompt slots, end/restart panel)

    // Optional per-frame check:
    //   If round is not active, do nothing
    //   If using timed prompts or dodge windows, update timers and handle missed/expired actions

    // --- BUTTON INPUT HANDLERS ---
    // Call this from the Left (<) UI Button OnClick
    public void OnLeftButtonPressed()
    {
        // Guard: ignore input if round is over
        // Pass "Left" into a shared input-evaluation helper
    }

    // Call this from the Right (>) UI Button OnClick
    public void OnRightButtonPressed()
    {
        // Guard: ignore input if round is over
        // Pass "Right" into a shared input-evaluation helper
    }

    // --- CORE GAMEPLAY LOGIC ---
    // EvaluateInput(pressedLane):
    //   1. Look at the current/front prompt (if none exists, spawn or refill first)
    //   2. Compare pressedLane and prompt action type against your rules:
    //      - Example hit: pressedLane matches an Attack prompt ->
    //          deal damage to opponent/bag, increase combo, consume prompt, spawn a new one
    //      - Example dodge: pressedLane matches a Dodge prompt ->
    //          avoid damage (optionally increase combo), consume prompt, spawn a new one
    //      - Example mistake: wrong lane or pressing attack on a dodge ->
    //          reset combo, optionally take damage or apply a brief cooldown/penalty
    //   3. Check win/lose conditions:
    //      - If opponent/bag HP <= 0 -> trigger Win state
    //      - Else if player HP <= 0 -> trigger Lose state
    //   4. Refresh UI

    // SpawnNextPrompt():
    //   - Pick a random lane (Left/Right) and action type
    //   - Add it to the upcoming queue/list so the visible slots stay filled

    // CheckEndConditions():
    //   - Set roundActive = false when HP hits zero on either side
    //   - Show a simple Win/Lose message and a Restart button

    // RestartRound():
    //   - Reset stats, clear/repopulate prompts, hide end screen, and refresh UI

    // --- UI REFRESH HELPER ---
    // RefreshUI():
    //   - Update player HP display and opponent/bag HP display
    //   - Update combo counter text
    //   - Update visual slots showing upcoming prompts (e.g., color, label, or active highlight)
}