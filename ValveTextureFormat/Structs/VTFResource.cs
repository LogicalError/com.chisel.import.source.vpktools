namespace Chisel.Import.Source.VPKTools
{
    struct VTFResource
    {
        public uint type; // Unique resource ID in the low three bytes, resource flags in the high byte
        public uint data; // Resource data (e.g. for a CRC) or offset from start of the file
    }
}
