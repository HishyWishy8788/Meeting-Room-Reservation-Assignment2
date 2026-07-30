namespace MeetingRoomReservationApp.Enums;

/// <summary>the seating layouts a meeting room can be set up in</summary>
public enum RoomLayoutType
{
    /// <summary>tables placed in a square with an open middle</summary>
    HollowSquare,

    /// <summary>tables placed in the shape of the letter u</summary>
    UShape,

    /// <summary>rows of desks all facing the front</summary>
    Classroom,

    /// <summary>large seating area used for presentations</summary>
    Auditorium
}
