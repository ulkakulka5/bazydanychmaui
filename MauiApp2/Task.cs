using LiteDB;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp2
{


    public class TodoTask
    {
        [BsonId]
        public int Id { get; set; }
        public string? Title { get; set; }
        public bool Isdone { get; set; }
    }

}
