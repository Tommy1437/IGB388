using UnityEngine;

public class DataLogging 
{
    public static DataLogging currentLog = new DataLogging();
    public static void Reset() => currentLog = new DataLogging();

    // Data to include in the log.
    public int shotsFired = 0;
    public int shotsHit = 0;
    public int headshots = 0;
    public int enemiesKilled = 0;
    public int powerupsCollected = 0;
    public float timeSpentUsingPistol = 0f;
    public float timeSpentUsingShotgun = 0f;
    public int playerDeaths = 0;
    public int itemsPickedUp = 0;
    public int checkpointsReached = 0;
    public int heathPacksUsed = 0;
    public float distanceTraveled = 0f;
    public int abilitiesUsed = 0;

    public string BuildLogString ()
    {
        return
        $"```Game Log\n" +
        $"User ID: {SystemInfo.deviceUniqueIdentifier.Substring(0, 4)}\n" +
        $"Time Played: {Time.time}\n" +
        $"Shots Fired: {shotsFired}\n" +
        $"Shots Hit: {shotsHit}\n" +
        $"Headshots: {headshots}\n" +
        $"Enemies Killed: {enemiesKilled}\n" +
        $"Powerups Collected: {powerupsCollected}\n" +
        $"Time Spent Using Pistol: {timeSpentUsingPistol}\n" +
        $"Time Spent Using Shotgun: {timeSpentUsingShotgun}\n" +
        $"Player Deaths: {playerDeaths}\n" +
        $"Items Picked Up: {itemsPickedUp}\n" +
        $"Checkpoints Reached: {checkpointsReached}\n" +
        $"Health Packs Used: {heathPacksUsed}\n" +
        $"Distance Traveled: {distanceTraveled}\n" +
        $"Abilities Used: {abilitiesUsed}```";
    }

    public void Shoot ()
    {
        // <All of the existing shooting logic is in here...>

        // New logging line is added to track when a shot is fired.
        DataLogging.currentLog.shotsFired++;
    }
}