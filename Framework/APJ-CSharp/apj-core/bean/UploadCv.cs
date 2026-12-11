using JavaCompat;

namespace bean
{
    public class UploadCv : UploadPj
    {
        public UploadCv()
        {
            setNomTable("CV_SCAN_UPLOAD");
        }

        public override void construirePK(Connection c)
        {
            preparePk("CVSCAN", "getsequploadscancv");
            setId(makePK(c));
        }
    }
}
