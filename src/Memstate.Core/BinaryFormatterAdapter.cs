using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Memstate
{
	public class BinaryFormatterAdapter : BinarySerializer
	{
#pragma warning disable SYSLIB0011 // Type or member is obsolete
        readonly BinaryFormatter _formatter = new BinaryFormatter();
#pragma warning restore SYSLIB0011 // Type or member is obsolete

        public override object ReadObject(Stream stream)
			=> _formatter.Deserialize(stream);

		public override void WriteObject(Stream stream, object @object)
			=> _formatter.Serialize(stream, @object);
	}
}