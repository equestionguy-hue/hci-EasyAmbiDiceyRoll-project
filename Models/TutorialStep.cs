public enum TutorialStep
{
    None,               // Tutorial inactive or completed
    SelectDice,         // Step 1: Tap a die in the tray
    RollDice,           // Step 2: Adjust modifiers & tap "Roll Dice"
    SaveProfile,        // Step 3: Tap "Save Game Action" in ResultsModal
    ManageProfiles,     // Step 4: Point out how to edit/delete the new profile card
    OpenOptions,         // Step 5: Tap the hamburger Options button
    SelectEditProfiles,  // Step 6: Tap "Edit Game Action Profiles"
    ChooseProfile,       // Step 7: Pick the saved profile from the list
    EditOrDeleteProfile  // Step 8: Save changes or delete the profile to finish
    
}