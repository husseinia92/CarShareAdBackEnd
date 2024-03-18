using System;
using System.Collections.Generic;
using System.Text;
using CarShareAd.Enums;

namespace CarShareAd.TabletsHealth
{
    public class TabletsHealthCreateDto
    {
        public Guid TabletId { get; set; }
        public HealthType Type { get; set; }
        public string Value { get; set; }
    }
}
