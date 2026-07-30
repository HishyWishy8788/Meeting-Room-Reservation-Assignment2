namespace MeetingRoomReservationApp.Enums;

/// <summary>the states a reservation request can be in</summary>
public enum RequestStatus
{
    /// <summary>the request was approved</summary>
    Accepted,

    /// <summary>the request was turned down</summary>
    Rejected,

    /// <summary>the request has not been looked at yet</summary>
    Pending
}
