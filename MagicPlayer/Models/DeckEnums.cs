namespace MagicPlayer.Models;

public enum DeckOrientation
{
    Upright, 
    Flat     
}

public enum DeckRotation
{
    Deg180, // Upright position like photo 2 (handle on top)
    Deg0,   // Flat position like photo 3 (handle on bottom)
    Deg90,  // Vertical side orientation (90 deg clockwise)
    Deg270  // Vertical opposite side orientation (270 deg clockwise)
}

public enum PlaybackStatus
{
    Stopped,
    Playing,
    Paused
}