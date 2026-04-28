using System;
using System.Collections.Generic;
using System.Text;

namespace SectionBQuestion1.Helpers
{
    internal class ServiceRequest
    {
        public ServiceRequest() { }
        public int ResidentId { get; set; }
        public string RequestType { get; set; }
        public int PriorityLevel { get; set; }
        public int SeverityLevel { get; set; }
        public int ResolutionTime { get; set; }
    }
}
