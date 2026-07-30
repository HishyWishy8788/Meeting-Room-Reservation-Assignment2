using MeetingRoomReservationApp.Enums;

namespace MeetingRoomReservationApp.Models;

/// <summary>holds one booking request made for a meeting room</summary>
public class ReservationRequest
{
    private int _requestID;
    private string _requestedBy = string.Empty;
    private string _description = string.Empty;
    private DateTime _startDateTime;
    private DateTime _endDateTime;
    private int _participantCount;
    private MeetingRoom _meetingRoom = null!;

    /// <summary>creates a reservation request that always starts out as pending</summary>
    public ReservationRequest(int requestID, string requestedBy, string description, DateTime startDateTime, DateTime endDateTime, int participantCount, MeetingRoom meetingRoom)
    {
        RequestID = requestID;
        RequestedBy = requestedBy;
        Description = description;
        //the start time is set first because the end time check compares itself against it
        StartDateTime = startDateTime;
        EndDateTime = endDateTime;
        ParticipantCount = participantCount;
        MeetingRoom = meetingRoom;
        RequestStatus = RequestStatus.Pending;
    }

    /// <summary>the id number given to this request by the manager</summary>
    public int RequestID
    {
        get { return _requestID; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(RequestID), "request id must be greater than zero.");
            }

            _requestID = value;
        }
    }

    /// <summary>the name of the person asking for the room, it cannot be blank</summary>
    public string RequestedBy
    {
        get { return _requestedBy; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("requested by is required and cannot be only spaces.", nameof(RequestedBy));
            }

            _requestedBy = value;
        }
    }

    /// <summary>what the meeting is about, it cannot be blank</summary>
    public string Description
    {
        get { return _description; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("description is required and cannot be only spaces.", nameof(Description));
            }

            _description = value;
        }
    }

    /// <summary>when the meeting starts, it has to be in the future</summary>
    public DateTime StartDateTime
    {
        get { return _startDateTime; }
        set
        {
            if (value <= DateTime.Now)
            {
                throw new ArgumentOutOfRangeException(nameof(StartDateTime), "the start date and time must be in the future.");
            }

            _startDateTime = value;
        }
    }

    /// <summary>when the meeting ends, it must be after the start and on the same day</summary>
    public DateTime EndDateTime
    {
        get { return _endDateTime; }
        set
        {
            if (value <= _startDateTime)
            {
                throw new ArgumentOutOfRangeException(nameof(EndDateTime), "the end date and time must be later than the start date and time.");
            }

            //.Date drops the time part so only the calendar day is compared
            if (value.Date != _startDateTime.Date)
            {
                throw new ArgumentException("the meeting must start and end on the same day.", nameof(EndDateTime));
            }

            _endDateTime = value;
        }
    }

    /// <summary>how many people are coming, it must be more than zero</summary>
    public int ParticipantCount
    {
        get { return _participantCount; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(ParticipantCount), "participant count must be greater than zero.");
            }

            _participantCount = value;
        }
    }

    /// <summary>the status of the request, it begins as pending</summary>
    public RequestStatus RequestStatus { get; private set; }

    /// <summary>the meeting room this request is for, it cannot be null</summary>
    public MeetingRoom MeetingRoom
    {
        get { return _meetingRoom; }
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(MeetingRoom), "a reservation request must have a meeting room.");
            }

            _meetingRoom = value;
        }
    }
}
