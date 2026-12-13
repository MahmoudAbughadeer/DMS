using DMS.DAL;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.BL
{
    public class clsDocumentTransfer
    {
        // Private Fields

        int _fromDepartmentID;
        int _toDepartmentID;


        // Properties

        public int? TransferID { get; private set; }

        public int AdditionalProcessID { get; set; }

        public int FromDepartmentID
        {
            get => _fromDepartmentID;
            set => _fromDepartmentID = value;
        }

        public int ToDepartmentID
        {
            get => _toDepartmentID;
            set => _toDepartmentID = value;
        }

        public int SentBy { get; set; }

        public string Note { get; set; }

        // Constructors

        public clsDocumentTransfer(
            int additionalProcessID,
            int fromDepartmentID,
            int toDepartmentID,
            int sentBy,
            string note)
        {
            AdditionalProcessID = additionalProcessID;
            FromDepartmentID = fromDepartmentID;
            ToDepartmentID = toDepartmentID;
            SentBy = sentBy;
            Note = note;
        }


        // Private Methods

        private bool AddNewTransfer()
        {
            TransferID = clsDocumentTransferData.AddNewTransfer(
                AdditionalProcessID,
                FromDepartmentID,
                ToDepartmentID,
                SentBy,
                Note
            );

            return TransferID.HasValue;
        }


        // Public Methods

        public bool Save()
        {
            // Basic validation

            if (AdditionalProcessID <= 0 ||
                FromDepartmentID <= 0 ||
                ToDepartmentID <= 0 ||
                SentBy <= 0 ||
                FromDepartmentID == ToDepartmentID)
            {
                return false;
            }

            if (TransferID.HasValue)
                return false;

            return AddNewTransfer();
        }


        // Static Methods

        public static DataTable GetIncomingTransfers(int departmentID)
        {
            return clsDocumentTransferData.GetIncomingTransfers(departmentID);
        }


        public static DataTable GetOutgoingTransfers(int departmentID)
        {
            return clsDocumentTransferData.GetOutgoingTransfers(departmentID);
        }


        public static bool MarkAsViewed(
            int transferID,
            int userID,
            int departmentID)
        {
            if (transferID <= 0 ||
                userID <= 0 ||
                departmentID <= 0)
            {
                return false;
            }

            return clsDocumentTransferData.MarkAsViewed(
                transferID,
                userID,
                departmentID
            );
        }


        public static int GetUnreadTransfersCount(int departmentID, int userID)
        {
            return clsDocumentTransferData.GetUnreadTransfersCount(departmentID, userID);
        }

    }
}
