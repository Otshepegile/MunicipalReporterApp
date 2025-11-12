// ServiceRequest.cs
using System;

namespace MunicipalReporterApp
{
    public enum RequestStatus { Pending, InProgress, Completed, Cancelled }
    public enum RequestPriority { Low, Medium, High, Emergency }
    public enum ServiceType { Water, Electricity, Waste, Road, Sanitation, Other }

    public class ServiceRequest
    {
        public string RequestId { get; set; }
        public string ResidentName { get; set; }
        public string Address { get; set; }
        public ServiceType Type { get; set; }
        public string Description { get; set; }
        public DateTime SubmitDate { get; set; }
        public RequestStatus Status { get; set; }
        public RequestPriority Priority { get; set; }
        public DateTime? CompletionDate { get; set; }
        public string AssignedTeam { get; set; }
        public double EstimatedHours { get; set; }

        public ServiceRequest(string id, string name, string address, ServiceType type,
                            string description, RequestPriority priority)
        {
            RequestId = id;
            ResidentName = name;
            Address = address;
            Type = type;
            Description = description;
            SubmitDate = DateTime.Now;
            Status = RequestStatus.Pending;
            Priority = priority;
        }

        public override string ToString()
        {
            return $"{RequestId}: {Type} - {Status}";
        }
    }
}