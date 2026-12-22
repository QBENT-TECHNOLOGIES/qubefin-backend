using System;
using System.Collections.Generic;
using System.Text;

namespace QubeFin.Global.Application.Groups.Models
{  
    public record GroupSummary(int Groups, int Members);
    public record IndividualSummary(int Members, int ActiveBorrowers);
    public record GroupAndIndividualSummary(GroupSummary GroupSummary, IndividualSummary IndividualSummary);
}
