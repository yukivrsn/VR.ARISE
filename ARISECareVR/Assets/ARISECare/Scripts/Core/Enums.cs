namespace ARISECare.Core
{
    public enum UserRole
    {
        Student = 0,
        Facilitator = 1,
        Therapist = 2,
        Guest = 3
    }

    public enum SessionState
    {
        Inactive = 0,
        WelcomeLobby = 1,
        CircleGathering = 2,
        BreathingExercise = 3,
        MoodReflection = 4,
        OpenDiscussion = 5,
        Concluded = 6
    }

    public enum AvatarColorTheme
    {
        SageGreen = 0,
        SoftTeal = 1,
        WarmCream = 2,
        MutedBlue = 3,
        Terracotta = 4
    }

    public enum BreathingTechnique
    {
        BoxBreathing4444 = 0,   // 4s Inhale, 4s Hold, 4s Exhale, 4s Hold
        Calming478 = 1,          // 4s Inhale, 7s Hold, 8s Exhale
        GentleDeepBreathing = 2  // 5s Inhale, 5s Exhale
    }

    public enum BreathingPhase
    {
        Inhale = 0,
        HoldFull = 1,
        Exhale = 2,
        HoldEmpty = 3
    }

    public enum MoodType
    {
        Peaceful = 0,
        Grounded = 1,
        Overwhelmed = 2,
        Anxious = 3,
        Grateful = 4,
        Hopeful = 5,
        Exhausted = 6,
        Reflective = 7
    }

    public enum InteractionPlatform
    {
        Desktop = 0,
        VR = 1,
        WebBrowser = 2
    }
}
