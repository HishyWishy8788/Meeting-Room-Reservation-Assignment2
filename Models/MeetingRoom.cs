using MeetingRoomReservationApp.Enums;

namespace MeetingRoomReservationApp.Models;

/// <summary>holds the details of one meeting room</summary>
public class MeetingRoom
{
    private string _roomNumber = string.Empty;
    private int _seatingCapacity;
    private string _roomImageFileName = string.Empty;

    /// <summary>creates a meeting room with all of its required values</summary>
    public MeetingRoom(string roomNumber, int seatingCapacity, RoomLayoutType roomLayoutType, string roomImageFileName)
    {
        RoomNumber = roomNumber;
        SeatingCapacity = seatingCapacity;
        RoomLayoutType = roomLayoutType;
        RoomImageFileName = roomImageFileName;
    }

    /// <summary>the room number, it cannot be blank</summary>
    public string RoomNumber
    {
        get { return _roomNumber; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("room number is required and cannot be only spaces.", nameof(RoomNumber));
            }

            _roomNumber = value;
        }
    }

    /// <summary>how many people can sit in the room, it must be more than zero</summary>
    public int SeatingCapacity
    {
        get { return _seatingCapacity; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(SeatingCapacity), "seating capacity must be greater than zero.");
            }

            _seatingCapacity = value;
        }
    }

    /// <summary>the seating layout used in this room</summary>
    public RoomLayoutType RoomLayoutType { get; set; }

    /// <summary>the picture file name for the room, it cannot be blank</summary>
    public string RoomImageFileName
    {
        get { return _roomImageFileName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("room image file name is required and cannot be only spaces.", nameof(RoomImageFileName));
            }

            _roomImageFileName = value;
        }
    }

    /// <summary>the small icon file name that matches the room layout</summary>
    public string RoomTypeIcon
    {
        get
        {
            switch (RoomLayoutType)
            {
                case RoomLayoutType.HollowSquare:
                    return "hollowsquare_icon.png";
                case RoomLayoutType.UShape:
                    return "ushape_icon.png";
                case RoomLayoutType.Classroom:
                    return "classroom_icon.png";
                case RoomLayoutType.Auditorium:
                    return "auditorium_icon.png";
                default:
                    return string.Empty; //never happens, every layout is listed above
            }
        }
    }
}
