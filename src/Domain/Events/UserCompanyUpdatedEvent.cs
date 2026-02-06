using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Domain.Events;
public class UserCompanyUpdatedEvent : BaseEvent
{
    public UserCompanyUpdatedEvent(Company item)
    {
        Item = item;
    }

    public Company Item { get; }
}