using HS.Utils;
using System;
using System.Collections.Generic;
using System.Text;
#if !NET20
using System.Threading.Tasks;
#endif
using HS.Utils.Text;

namespace HS.Log.Logger
{
    public abstract class ILogger
    {
        private static readonly Random Random = new Random(20201223);
        private string ID { get; set; }
        public ILogger() { ID = Random.NextString(20); }

#if !NET20
        public abstract Task WriteAsync(LogData Data);
#endif
        public abstract void Write(LogData Data);

        public abstract void Dispose();

        public virtual bool Equals(ILogger other) { return other != null && other.ID == ID; }
    }
}
