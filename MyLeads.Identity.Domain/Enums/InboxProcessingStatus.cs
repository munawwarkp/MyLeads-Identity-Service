using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Identity.Domain.Enums
{
    public enum InboxProcessingStatus
    {
        //Event has been claimed, but processing isn't complete.
        Processing = 1,
        Processed = 2, //Email sending completed successfully.
        
        Failed = 3
    }
}
