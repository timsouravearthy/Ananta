namespace Anantaa.Utils.Classes
{
    public class AuditLogMessage
    {
        public const string Login = "{0} Logged In at {1} from {2}"; //Nitesh Logged In at 22/10/2050 from IPAddress
        public const string TryLogin = "ClientID {0} Inactive User Tried to Logged In at {1} from {2}"; 
        public const string Logout = "{0} Logged Out {1} from {2}"; //Nitesh Logged In at 22/10/2050 from IPAddress
        public const string View = "View {0}";
        public const string Sentmail = "Sentemail {0}";
        public const string Designationscreate = "Added Designation {0}"; //Added Designation Administrator
        public const string Designationsedit = "Updated Designation {0}";
        public const string Designationsdelete = "Deleted Designation {0}";
        public const string Designationsview = "View Designation {0}";
        public const string DocumentTypecreate = "Added Document Type {0}";
        public const string DocumentTypeedit = "Updated Document Type {0}";
        public const string DocumentTypedelete = "Deleted Document Type {0}";
        public const string DocumentTypeview = "View Document Type {0}";
        public const string FollowUpTypecreate = "Added Follow Up Type {0}";
        public const string FollowUpTypeedit = "Updated Follow Up Type {0}";
        public const string FollowUpTypedelete = "Deleted Follow Up Type {0}";
        public const string DeleteDocument = "Deleted Document {0}";
        public const string Merged = "{0} {1} merged with {2}";
        public const string Organizationcreate = "Added Organization {0}";
        public const string Organizationedit = "Updated Organization {0}";
        public const string Organizationdelete = "Deleted Organization {0}";
        public const string Organizationview = "View Organization {0}";
        public const string Peoplecreate = "Added Person {0}";
        public const string Peopleedit = "Updated Person {0}";
        public const string Peopledelete = "Deleted Person {0}";
        public const string Peopleview = "View Person {0}";
        public const string Taskcreate = "Added Task {0}";
        public const string Taskclose = "Closed Task {0}";
        public const string Taskedit = "Edit Task {0}";
        public const string PriorityCreate = "Added Priority {0}";
        public const string Priorityedit = "Updated Priority {0}";
        public const string Prioritydelete = "Deleted Priority {0}";
        public const string PageMasterCreate = "Added Page Master {0}";
        public const string PageMasteredit = "Updated Page Master {0}";
        public const string PageMasterdelete = "Deleted Page Master {0}";
        public const string PageGroupCreate = "Added Page Group Master {0}";
        public const string PageGroupedit = "Updated Page Group Master {0}";
        public const string PageGroupdelete = "Deleted Page Group Master {0}";
        public const string ProjectCreate = "Added Project {0}";
        public const string Projectedit = "Updated Project {0}";
        public const string Projectview = "View Project {0}";
        public const string Projectdelete = "Deleted Project {0}";
        public const string Projecttypecreate = "Added Project Type {0}";
        public const string Projecttypeedit = "Updated Project Type {0}";
        public const string Projecttypedelete = "Deleted Project Type {0}";
        public const string Referralcreate = "Added Referral Sources {0}";
        public const string Referraledit = "Updated Referral Sources {0}";
        public const string Referraldelete = "Deleted Referral Sources  {0}";
        public const string ReferralView = "View Referral Sources {0}";
        public const string RoleMastercreate = "Added Role Master {0}";
        public const string RoleMasteredit = "Updated Role Master {0}";
        public const string RoleMasterdelete = "Deleted Role Master  {0}";
        public const string RoleMasterview = "View Role Master {0}";
        public const string Settingcreate = "Added Setting {0}";
        public const string Settingedit = "Updated Setting {0}";
        public const string Settingdelete = "Deleted Setting {0}";
        public const string Settingview = "View Setting {0}";
        public const string Statuscreate = "Added Status {0}";
        public const string Statusedit = "Updated Status {0}";
        public const string Statusdelete = "Deleted Status {0}";
        public const string Statusview = "View Status {0}";
        public const string itemcreate = "Added Item {0}";
        public const string Itemedit = "Updated Item {0}";
        public const string Itemdelete = "Deleted Item {0}";
        public const string quotationcreate = "Added Quotation {0}";
        public const string quotationprint = "Print Quotation {0}";
        public const string departmentcreate = "Added Department {0}";
        public const string departmentupdate = "Updated Department {0}";
        public const string itemgroupcreate = "Added Item Group {0}";
        public const string Itemgroupedit = "Updated Item Group {0}";
        public const string Itemgroupdelete = "Deleted Item Group {0}";
        public const string SystemUsercreate = "Added System User {0}";
        public const string SystemUseredit = "Updated System User {0}";
        public const string SystemUserdelete = "Deleted System User {0}";
        public const string SystemUserdetails = "View System User {0}";
        public const string UpdateEmergencyContact = "Updated Emergency Contact {0}";
        //public const string Salarycreate = "Added Salary {0}";
        //public const string Salaryedit = "Updated Salary {0}";
        public const string Bankcreate = "Added Bank Details {0}";
        public const string Bankedit = "Updated Bank Details {0}";
        public const string AddLead = "Added Lead For Project {0}";
        public const string AddProjectFollowUp = "Added Project Follow Up {0}";
        public const string AddPerson = "Added People {0}";
        public const string EditProjectFollowUp = "Updated Project Follow Up {0}";
        public const string UpdateProjectdoc = "Updated Project Document {0}";
        public const string UpdateEmailTemplatedoc = "Updated EmailTemplate Document {0}";
        #region Oldlogmessages
        //public const string Login = "Logged In <User>";
        //public const string Logout = "Logged Out <User>";

        //public const string View = "View {0}";

        //public const string Sentmail = "Sentemail {0}";

        //public const string DeleteLead = "Delete Lead <LeadName>";
        //public const string Designationscreate = "Added Designation <Designation>";
        //public const string Designationsedit = "Updated Designation <Designation>";
        //public const string Designationsdelete = "Deleted Designation <Designation>";
        //public const string Designationsview = "View Designation <Designation>";

        //public const string DocumentTypecreate = "Added Document Type <Document>";
        //public const string DocumentTypeedit = "Updated Document Type <Document>";
        //public const string DocumentTypedelete = "Deleted Document Type <Document>";
        //public const string DocumentTypeview = "View Document Type <Document>";

        //public const string FollowUpTypecreate = "Added Follow Up Type <FollowUpType>";
        //public const string FollowUpTypeedit = "Updated Follow Up Type <FollowUpType>";
        //public const string FollowUpTypedelete = "Deleted Follow Up Type <FollowUpType>";

        //public const string DeleteDocument = "Deleted Document <Documentuploaded>";

        //public const string Merged = "<TableName> <FromID> merged with <ToID>";

        //public const string Organizationcreate = "Added Organization <Organization>";
        //public const string Organizationedit = "Updated Organization <Organization>";
        //public const string Organizationdelete = "Deleted Organization <Organization>";
        //public const string Organizationview = "View Organization <Organization>";

        //public const string Peoplecreate = "Added Person <People>";
        //public const string Peopleedit = "Updated Person <People>";
        //public const string Peopledelete = "Deleted Person <People>";
        //public const string Peopleview = "View Person <People>";

        //public const string Taskcreate = "Added Task <Task>";
        //public const string Taskclose = "Closed Task <Task>";

        //public const string PriorityCreate = "Added Priority <Priority>";
        //public const string Priorityedit = "Updated Priority <Priority>";        
        //public const string Prioritydelete = "Deleted Priority <Priority>";

        //public const string PageMasterCreate = "Added Page Master <PageAccess_URL>";
        //public const string PageMasteredit = "Updated Page Master <PageAccess_URL>";
        //public const string PageMasterdelete = "Deleted Page Master <PageAccess_URL>";

        //public const string PageGroupCreate = "Added Page Group Master <GroupName>";
        //public const string PageGroupedit = "Updated Page Group Master <GroupName>";
        //public const string PageGroupdelete = "Deleted Page Group Master <GroupName>";

        //public const string ProjectCreate = "Added Project <Project>";
        //public const string Projectedit = "Updated Project <Project>";
        //public const string Projectview = "View Project <Project>";
        //public const string Projectdelete = "Deleted Project <Project>";

        //public const string Projecttypecreate = "Added Project Type <ProjectType>";
        //public const string Projecttypeedit = "Updated Project Type <ProjectType>";
        //public const string Projecttypedelete = "Deleted Project Type <ProjectType>";


        //public const string Referralcreate = "Added Referral Sources <Referral>";
        //public const string Referraledit = "Updated Referral Sources <Referral>";
        //public const string Referraldelete = "Deleted Referral Sources  <Referral>";
        //public const string ReferralView = "View Referral Sources <Referral>";

        //public const string RoleMastercreate = "Added Role Master <RoleMaster>";
        //public const string RoleMasteredit = "Updated Role Master <RoleMaster>";
        //public const string RoleMasterdelete = "Deleted Role Master  <RoleMaster>";
        //public const string RoleMasterview = "View Role Master <RoleMaster>";

        //public const string Settingcreate = "Added Setting <Setting>";
        //public const string Settingedit = "Updated Setting <Setting>";
        //public const string Settingdelete = "Deleted Setting <Setting>";
        //public const string Settingview = "View Setting <Setting>";

        //public const string Statuscreate = "Added Status <StatusMaster>";
        //public const string Statusedit = "Updated Status <StatusMaster>";
        //public const string Statusdelete = "Deleted Status <StatusMaster>";
        //public const string Statusview = "View Status <StatusMaster>";

        //public const string itemcreate = "Added Item <ItemName>";
        //public const string Itemedit = "Updated Item <ItemName>";
        //public const string Itemdelete = "Deleted Item <ItemName>";

        //public const string quotationcreate = "Added Quotation <Quotation>";
        //public const string quotationprint = "Print Quotation <Quotation>";
        //public const string departmentcreate = "Added Department <ItemGroup>";
        //public const string departmentupdate = "Updated Department <ItemGroup>";

        //public const string itemgroupcreate = "Added Item Group <ItemGroup>";
        //public const string Itemgroupedit = "Updated Item Group <ItemGroup>";
        //public const string Itemgroupdelete = "Deleted Item Group <ItemGroup>";

        //public const string SystemUsercreate = "Added System User <SystemUser>";
        //public const string SystemUseredit = "Updated System User <SystemUser>";
        //public const string SystemUserdelete = "Deleted System User <SystemUser>";
        //public const string SystemUserdetails = "View System User <SystemUser>";

        //public const string UpdateEmergencyContact = "Updated Emergency Contact <Updateemergency>";

        //public const string Salarycreate = "Added Salary <Salary>";
        //public const string Salaryedit = "Updated Salary <Salary>";


        //public const string Bankcreate = "Added Bank Details <Bank>";
        //public const string Bankedit = "Updated Bank Details <Bank>";


        //public const string AddLead = "Added Lead For Project <Project>";
        //public const string AddProjectFollowUp = "Added Project Follow Up <ProjectFollowUp>";
        //public const string AddPerson = "Added People <People>";
        //public const string EditProjectFollowUp = "Updated Project Follow Up <ProjectFollowUp>";
        //public const string UpdateProjectdoc = "Updated Project Document <Document>";
        #endregion
    }
}
