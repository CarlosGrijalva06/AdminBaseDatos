using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MongoDB.Form;

namespace MongoDB
{

    public class ReferenciaAduanal
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Referencia { get; set; }
        public string Cliente { get; set; }
        public string Pedimento { get; set; }
        public string Estatus { get; set; }
        public List<string> DocumentosRecibidos { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
