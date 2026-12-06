using System;
using System.Collections.Generic;
using System.Text;

namespace Lab2.DataAccess.Interfaces
{
    public interface IPublisherRepository
    {
        IEnumerable<Publisher> GetAll();
    }
}