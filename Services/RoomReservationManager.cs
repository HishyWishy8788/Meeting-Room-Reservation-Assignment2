using MeetingRoomReservationApp.Enums;
using MeetingRoomReservationApp.Models;

namespace MeetingRoomReservationApp.Services;

/// <summary>keeps the meeting rooms and the reservation requests together in one place</summary>
public class RoomReservationManager
{
    private List<MeetingRoom> _meetingRooms = new List<MeetingRoom>();
    private List<ReservationRequest> _reservationRequests = new List<ReservationRequest>();
    private int _nextRequestID = 1;

    /// <summary>creates a manager with no rooms and no requests yet</summary>
    public RoomReservationManager()
    {
    }

    /// <summary>creates a meeting room, adds it to the list and gives it back</summary>
    public MeetingRoom AddMeetingRoom(string roomNumber, int seatingCapacity, RoomLayoutType roomLayoutType, string roomImageFileName)
    {
        if (FindMeetingRoom(roomNumber) != null)
        {
            throw new ArgumentException("a meeting room with that room number already exists.", nameof(roomNumber));
        }

        MeetingRoom newRoom = new MeetingRoom(roomNumber, seatingCapacity, roomLayoutType, roomImageFileName);
        _meetingRooms.Add(newRoom);
        return newRoom;
    }

    /// <summary>creates a reservation request for an existing room, adds it to the list and gives it back</summary>
    public ReservationRequest AddReservationRequest(string roomNumber, string requestedBy, string description, DateTime startDateTime, DateTime endDateTime, int participantCount)
    {
        MeetingRoom? room = FindMeetingRoom(roomNumber);

        if (room == null)
        {
            throw new ArgumentException("that room number was not found.", nameof(roomNumber));
        }

        if (participantCount > room.SeatingCapacity)
        {
            throw new ArgumentOutOfRangeException(nameof(participantCount), "the number of participants is more than the seating capacity of the room.");
        }

        //the request is built first so a bad value throws before the next id is used up
        ReservationRequest newRequest = new ReservationRequest(_nextRequestID, requestedBy, description, startDateTime, endDateTime, participantCount, room);
        _reservationRequests.Add(newRequest);
        _nextRequestID++;
        return newRequest;
    }

    /// <summary>gives back a copy of the list of all meeting rooms</summary>
    public List<MeetingRoom> GetMeetingRooms()
    {
        //a new list is returned so outside code cannot add or remove the manager's rooms
        return new List<MeetingRoom>(_meetingRooms);
    }

    /// <summary>gives back all of the requests made for one room number</summary>
    public List<ReservationRequest> GetRequestsForRoom(string roomNumber)
    {
        List<ReservationRequest> requestsForRoom = new List<ReservationRequest>();

        foreach (ReservationRequest request in _reservationRequests)
        {
            if (string.Equals(request.MeetingRoom.RoomNumber, roomNumber, StringComparison.OrdinalIgnoreCase))
            {
                requestsForRoom.Add(request);
            }
        }

        return requestsForRoom;
    }

    /// <summary>looks for a room by its number ignoring capital letters, returns null when it is not there</summary>
    private MeetingRoom? FindMeetingRoom(string roomNumber)
    {
        foreach (MeetingRoom room in _meetingRooms)
        {
            if (string.Equals(room.RoomNumber, roomNumber, StringComparison.OrdinalIgnoreCase))
            {
                return room;
            }
        }

        return null;
    }
}
