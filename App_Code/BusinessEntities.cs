using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

public class BusinessEntities
{

    public BusinessEntities()
    {
    }

    private string _StuAadharNo;
    public string StuAadharNo
    {
        get { return _StuAadharNo; }
        set { _StuAadharNo = value; }
    }

    private string _Addharcard_Proof;
    public string Addharcard_Proof
    {
        get { return _Addharcard_Proof; }
        set { _Addharcard_Proof = value; }
    }

    private string _Stu_AddressProof;
    public string Stu_AddressProof
    {
        get { return _Stu_AddressProof; }
        set { _Stu_AddressProof = value; }
    }

    private string _StuOccupation;
    public string StuOccupation
    {
        get { return _StuOccupation; }
        set { _StuOccupation = value; }
    }

    private string _Stu_BirthCertificate;
    public string Stu_BirthCertificate
    {
        get { return _Stu_BirthCertificate; }
        set { _Stu_BirthCertificate = value; }
    }

    private string _Stu_LastScoolMarkSheet;
    public string Stu_LastScoolMarkSheet
    {
        get { return _Stu_LastScoolMarkSheet; }
        set { _Stu_LastScoolMarkSheet = value; }
    }

    private string _ReceiptDate;
    public string ReceiptDate
    {
        get { return _ReceiptDate; }
        set { _ReceiptDate = value; }
    }

    private string _Stu_Surname;
    public string Stu_Surname
    {
        get { return _Stu_Surname; }
        set { _Stu_Surname = value; }
    }
    private string _apaarID;
    public string apaarID
    {
        get { return _apaarID; }
        set { _apaarID = value; }
    }

    private string _Apaar_ID;
    public string Apaar_ID
    {
        get { return _Apaar_ID; }
        set { _Apaar_ID = value; }
    }

    private string _PAN;
    public string PAN
    {
        get { return _PAN; }
        set { _PAN = value; }
    }

    private string _RegistrationFee;
    public string RegistrationFee
    {
        get { return _RegistrationFee; }
        set { _RegistrationFee = value; }
    }
    private decimal _TotalAmount;
    public decimal TotalAmount
    {
        get { return _TotalAmount; }
        set { _TotalAmount = value; }
    }
    
    private string _pen;
    public string pen
    {
        get { return _pen; }
        set { _pen = value; }
    }

    private string _N;
    public string N
    {
        get { return _N; }
        set { _N = value; }
    }

    private string _P;
    public string P
    {
        get { return _P; }
        set { _P = value; }
    }

    private string _Q;
    public string Q
    {
        get { return _Q; }
        set { _Q = value; }
    }

    private string _R;
    public string R
    {
        get { return _R; }
        set { _R = value; }
    }


    private string _L;
    public string L
    {
        get { return _L; }
        set { _L = value; }
    }
    private string _K;
    public string K
    {
        get { return _K; }
        set { _K = value; }
    }
    private string _M;
    public string M
    {
        get { return _M; }
        set { _M = value; }
    }






    private decimal _totalcardAmount;
    public decimal totalcardAmount
    {
        get { return _totalcardAmount; }
        set { _totalcardAmount = value; }
    }



    private string _ProjectName;
    public string ProjectName
    {
        get { return _ProjectName; }
        set { _ProjectName = value; }
    }



    private string _Sector_Name;
    public string Sector_Name
    {
        get { return _Sector_Name; }
        set { _Sector_Name = value; }
    }


    private string _state;
    public string state
    {
        get { return _state; }
        set { _state = value; }
    }

    private string _AM;
    public string AM
    {
        get { return _AM; }
        set { _AM = value; }
    }

    private string _PM;
    public string PM
    {
        get { return _PM; }
        set { _PM = value; }
    }


    private string _McqSubject;
    public string McqSubject
    {
        get { return _McqSubject; }
        set { _McqSubject = value; }
    }

    private string _McqSemester;
    public string McqSemester
    {
        get { return _McqSemester; }
        set { _McqSemester = value; }
    }

  

    private string _Question;
    public string Question
    {
        get { return _Question; }
        set { _Question = value; }
    }

    private string _option_A;
    public string option_A
    {
        get { return _option_A; }
        set { _option_A = value; }

    }

    private string _option_B;
    public string option_B
    {
        get { return _option_B; }
        set { _option_B = value; }

    }

    private string _option_c;
    public string option_c
    {
        get { return _option_c; }
        set { _option_c = value; }

    }

    private string _option_D;
    public string option_D
    {
        get { return _option_D; }
        set { _option_D = value; }

    }

    private string _Answer;
    public string Answer
    {
        get { return _Answer; }
        set { _Answer = value; }

    }


    private string _studPerAddress;
    public string studPerAddress
    {
        get { return _studPerAddress; }
        set { _studPerAddress = value; }
    }

    private string _EnquiryFor;
    public string EnquiryFor
    {
        get { return _EnquiryFor; }
        set { _EnquiryFor = value; }
    }


    private string _Reference;
    public string Reference
    {
        get { return _Reference; }
        set { _Reference = value; }
    }
    
    //   new BusinessEntities  for Accounts
    #region new BusinessEntities  for Accounts


    private string _MM;
    public string MM
    {
        get { return _MM; }
        set { _MM = value; }
    }

    private string _Expenditure_Code;
    public string Expenditure_Code
    {
        get { return _Expenditure_Code; }
        set { _Expenditure_Code = value; }
    }

    private string _For_College_School;
    public string For_College_School
    {
        get { return _For_College_School; }
        set { _For_College_School = value; }
    }

       private string _isInOutPaid;
       public string isInOutPaid
       {
           get { return _isInOutPaid; }
           set { _isInOutPaid = value; }
       }

    #endregion new BusinessEntities  for Accounts



    private string _Noof_month_set;
    public string Noof_month_set
    {
        get { return _Noof_month_set; }
        set { _Noof_month_set = value; }
    }


    private string _AadharNo;
    public string AadharNo
    {
        get { return _AadharNo; }
        set { _AadharNo = value; }
    }


    private string _HandicapId;
    public string HandicapId
    {
        get { return _HandicapId; }
        set { _HandicapId = value; }
    }

    private string _Datenew;
    
     

    public string Datenew
    {
        get { return _Datenew; }
        set { _Datenew = value; }
    }
    private string _subject1;

    public string subject1
    {
        get { return _subject1; }
        set { _subject1 = value; }
    }
    private string _subject2;

    public string subject2
    {
        get { return _subject2; }
        set { _subject2 = value; }
    }

    private string _subject3;

    public string subject3
    {
        get { return _subject3; }
        set { _subject3 = value; }
    }

    private string _subject4;

    public string subject4
    {
        get { return _subject4; }
        set { _subject4 = value; }
    }

    private string _subject5;

    public string subject5
    {
        get { return _subject5; }
        set { _subject5 = value; }
    }

    private string _gr_number;

    public string gr_number
    {
        get { return _gr_number; }
        set { _gr_number = value; }
    }

    private string _installmment_isbounced;

    public string installmment_isbounced
    {
        get { return _installmment_isbounced; }
        set { _installmment_isbounced = value; }
    }
    private string _YY;
    public string YY
    {
        get { return _YY; }
        set { _YY = value; }
    }
    private string _subject6;

    public string subject6
    {
        get { return _subject6; }
        set { _subject6 = value; }
    }

    private string _subject7;

    public string subject7
    {
        get { return _subject7; }
        set { _subject7 = value; }
    }


    private string _subject8;

    public string subject8
    {
        get { return _subject8; }
        set { _subject8 = value; }
    }

    private string _subject9;

    public string subject9
    {
        get { return _subject9; }
        set { _subject9 = value; }
    }

    private string _subject10;

    public string subject10
    {
        get { return _subject10; }
        set { _subject10 = value; }
    }

    private string _MotherMail;
    public string MotherMail
    {
        get { return _MotherMail; }
        set { _MotherMail = value; }
    }
    private string _TW;
    public string TW
    {
        get { return _TW; }
        set { _TW = value; }
    }
    private string _institute;
    public string institute
    {
        get { return _institute; }
        set { _institute = value; }
    }
    private string _SGPA1;

    public string SGPA1
    {
        get { return _SGPA1; }
        set { _SGPA1 = value; }
    }
    private string _Semester;

       public string Semester
    {
        get { return _Semester; }
        set { _Semester = value; }
    }
       private string _TotalCheque;

       public string TotalCheque
       {
           get { return _TotalCheque; }
           set { _TotalCheque = value; }
       }
    private string _Grade4;

    public string Grade4
    {
        get { return _Grade4; }
        set { _Grade4 = value; }
    }
    private string _SC2;

     public string SC2
    {
        get { return _SC2; }
        set { _SC2 = value; }
    }

     private string _SGPA3;
     public string SGPA3
     {
         get { return _SGPA3; }
         set { _SGPA3 = value; }
     }
     private string _SC4;

     public string SC4
     {
         get { return _SC4; }
         set { _SC4 = value; }
     }
     private string _tablename;

     public string tablename
     {
         get { return _tablename; }
         set { _tablename = value; }
     }
    private string _Noof_month_DanceFee;
    public string Noof_month_DanceFee
    {
        get { return _Noof_month_DanceFee; }
        set { _Noof_month_DanceFee = value; }
    }

    private Int32 _ID;
    public Int32 ID
    {
        get { return _ID; }
        set { _ID = value; }
    }
    private string _Remark4;
    public string Remark4
    {
        get { return _Remark4; }
        set { _Remark4 = value; }
    }
    private Int32 _ReturnAmountTostudent;
    public Int32 ReturnAmountTostudent
    {
        get { return _ReturnAmountTostudent; }
        set { _ReturnAmountTostudent = value; }
    }
    private Int32 _UID;
    public Int32 UID
    {
        get { return _UID; }
        set { _UID = value; }
    }
    private Int32 _NoofUniformSet;
    public Int32 NoofUniformSet
    {
        get { return _NoofUniformSet; }
        set { _NoofUniformSet = value; }
    }

    private Int32 _FeeTypeint;
    public Int32 FeeTypeint
    {
        get { return _FeeTypeint; }
        set { _FeeTypeint = value; }
    }

    private decimal _GrandUniform;
    public decimal GrandUniform
    {
        get { return _GrandUniform; }
        set { _GrandUniform = value; }
    }

    private decimal _SingleMonthFee;
    public decimal SingleMonthFee
    {
        get { return _SingleMonthFee; }
        set { _SingleMonthFee = value; }
    }

    private decimal _GrandBook;
    public decimal GrandBook
    {
        get { return _GrandBook; }
        set { _GrandBook = value; }
    }

    private decimal _ComputerMonth;
    public decimal ComputerMonth
    {
        get { return _ComputerMonth; }
        set { _ComputerMonth = value; }
    }

    private decimal _TotalNoofMonth;
    public decimal TotalNoofMonth
    {
        get { return _TotalNoofMonth; }
        set { _TotalNoofMonth = value; }
    }

    private decimal _GrandMonth;
    public decimal GrandMonth
    {
        get { return _GrandMonth; }
        set { _GrandMonth = value; }
    }

    private decimal _GrandCalender;
    public decimal GrandCalender
    {
        get { return _GrandCalender; }
        set { _GrandCalender = value; }
    }

    private decimal _GrandIDCard;
    public decimal GrandIDCard
    {
        get { return _GrandIDCard; }
        set { _GrandIDCard = value; }
    }

    private string _BatchCode;
    public string BatchCode
    {
        get { return _BatchCode; }
        set { _BatchCode = value; }
    }

    private string _AdditionalFeeTypeStr;
    public string AdditionalFeeTypeStr
    {
        get { return _AdditionalFeeTypeStr; }
        set { _AdditionalFeeTypeStr = value; }
    }

    private decimal _AdditionalFee;
    public decimal AdditionalFee
    {
        get { return _AdditionalFee; }
        set { _AdditionalFee = value; }
    }

    private decimal _GrandAdditionalFee;
    public decimal GrandAdditionalFee
    {
        get { return _GrandAdditionalFee; }
        set { _GrandAdditionalFee = value; }
    }


    private string _UniformTypeStr;
    public string UniformTypeStr
    {
        get { return _UniformTypeStr; }
        set { _UniformTypeStr = value; }
    }

    private string _FeeType;
    public string FeeType
    {
        get { return _FeeType; }
        set { _FeeType = value; }
    }

    private string _size;
    public string size
    {
        get { return _size; }
        set { _size = value; }
    }

    private string _Unifomrsize;
    public string Unifomrsize
    {
        get { return _Unifomrsize; }
        set { _Unifomrsize = value; }
    }

    private string _BatchFor;
    public string BatchFor
    {
        get { return _BatchFor; }
        set { _BatchFor = value; }
    }

    private string _ClassFor;
    public string ClassFor
    {
        get { return _ClassFor; }
        set { _ClassFor = value; }
    }

    private string _Stream;
    public string Stream
    {
        get { return _Stream; }
        set { _Stream = value; }
    }

    private Int32 _formnumber2;
    public Int32 formnumber2 
    {
        get { return _formnumber2; }
        set { _formnumber2 = value; }
    }

    private Int32 _Class;
    public Int32 Class
    {
        get { return _Class; }
        set { _Class = value; }
    }


    private Int32 _BookSetNo;
    public Int32 BookSetNo
    {
        get { return _BookSetNo; }
        set { _BookSetNo = value; }
    }

    private string _Division;
    public string Division
    {
        get { return _Division; }
        set { _Division = value; }
    }

    private string _ClassGroup;
    public string ClassGroup
    {
        get { return _ClassGroup; }
        set { _ClassGroup = value; }
    }

    private Int32 _LastRollNumber;
    public Int32 LastRollNumber
    {
        get { return _LastRollNumber; }
        set { _LastRollNumber = value; }
    }

    private Int32 _MaxstudentClass;
    public Int32 MaxstudentClass
    {
        get { return _MaxstudentClass; }
        set { _MaxstudentClass = value; }
    }

    private string _Subject;
    public string Subject
    {
        get { return _Subject; }
        set { _Subject = value; }
    }

    private decimal _AdmissionFee;
    public decimal AdmissionFee
    {
        get { return _AdmissionFee; }
        set { _AdmissionFee = value; }
    }

    private decimal _TutionFee;
    public decimal TutionFee
    {
        get { return _TutionFee; }
        set { _TutionFee = value; }
    }

    private decimal _Total_Month_Fee;
    public decimal Total_Month_Fee
    {
        get { return _Total_Month_Fee; }
        set { _Total_Month_Fee = value; }
    }

    private decimal _TermFee;
    public decimal TermFee
    {
        get { return _TermFee; }
        set { _TermFee = value; }
    }

    private decimal _NoofBookset;
    public decimal NoofBookset
    {
        get { return _NoofBookset; }
        set { _NoofBookset = value; }
    }

    private decimal _ExaminationFee;
    public decimal ExaminationFee
    {
        get { return _ExaminationFee; }
        set { _ExaminationFee = value; }
    }

    private decimal _TermFee2;
    public decimal TermFee2
    {
        get { return _TermFee2; }
        set { _TermFee2 = value; }
    }

    private decimal _GymkhanaFee;
    public decimal GymkhanaFee
    {
        get { return _GymkhanaFee; }
        set { _GymkhanaFee = value; }
    }

    private decimal _OtherFee;
    public decimal OtherFee
    {
        get { return _OtherFee; }
        set { _OtherFee = value; }
    }

    private decimal _IDCardFee;
    public decimal IDCardFee
    {
        get { return _IDCardFee; }
        set { _IDCardFee = value; }
    }

    private decimal _ITFee;
    public decimal ITFee
    {
        get { return _ITFee; }
        set { _ITFee = value; }
    }

    private decimal _LibraryFee;
    public decimal LibraryFee
    {
        get { return _LibraryFee; }
        set { _LibraryFee = value; }
    }

    private decimal _SceinceFee;
    public decimal SceinceFee
    {
        get { return _SceinceFee; }
        set { _SceinceFee = value; }
    }

    private decimal _ComputerFee;
    public decimal ComputerFee
    {
        get { return _ComputerFee; }
        set { _ComputerFee = value; }
    }

    private decimal _ElectronicFee;
    public decimal ElectronicFee
    {
        get { return _ElectronicFee; }
        set { _ElectronicFee = value; }
    }

    private Int32 _CurrentStrength;
    public Int32 CurrentStrength
    {
        get { return _CurrentStrength; }
        set { _CurrentStrength = value; }
    }

    private Int64 _ClassStrength;
    public Int64 ClassStrength
    {
        get { return _ClassStrength; }
        set { _ClassStrength = value; }
    }

    private decimal _TotalFee;
    public decimal TotalFee
    {
        get { return _TotalFee; }
        set { _TotalFee = value; }
    }

    private decimal _TotalFee_a;
    public decimal TotalFee_a
    {
        get { return _TotalFee_a; }
        set { _TotalFee_a = value; }
    }

    private decimal _TotalFee_b;
    public decimal TotalFee_b
    {
        get { return _TotalFee_b; }
        set { _TotalFee_b = value; }
    }

    private decimal _TotalBatchFee;
    public decimal TotalBatchFee
    {
        get { return _TotalBatchFee; }
        set { _TotalBatchFee = value; }
    }

    private Int32 _Year;
    public Int32 Year
    {
        get { return _Year; }
        set { _Year = value; }
    }

    private Int32 _RollNumber;
    public Int32 RollNumber
    {
        get { return _RollNumber; }
        set { _RollNumber = value; }
    }

    private string _Applicant;
    public string Applicant
    {
        get { return _Applicant; }
        set { _Applicant = value; }
    }

    private string _Name;
    public string Name
    {
        get { return _Name; }
        set { _Name = value; }
    }

    private string _FatherName;
    public string FatherName
    {
        get { return _FatherName; }
        set { _FatherName = value; }
    }

    private string _SurName;
    public string SurName
    {
        get { return _SurName; }
        set { _SurName = value; }
    }

    private string _GRNumber;
    public string GRNumber
    {
        get { return _GRNumber; }
        set { _GRNumber = value; }
    }

    private string _FormNumber;
    public string FormNumber
    {
        get { return _FormNumber; }
        set { _FormNumber = value; }
    }

    private decimal _DiscountFee;
    public decimal DiscountFee
    {
        get { return _DiscountFee; }
        set { _DiscountFee = value; }
    }

    private decimal _NetFee;
    public decimal NetFee
    {
        get { return _NetFee; }
        set { _NetFee = value; }
    }

    private decimal _PaidFee;
    public decimal PaidFee
    {
        get { return _PaidFee; }
        set { _PaidFee = value; }
    }

    private decimal _BalanceFee;
    public decimal BalanceFee
    {
        get { return _BalanceFee; }
        set { _BalanceFee = value; }
    }

    private Int32 _ChequeNo;
    public Int32 ChequeNo
    {
        get { return _ChequeNo; }
        set { _ChequeNo = value; }
    }



    private string _BankName;
    public string BankName
    {
        get { return _BankName; }
        set { _BankName = value; }
    }

    private string _BranchName;
    public string BranchName
    {
        get { return _BranchName; }
        set { _BranchName = value; }
    }

    private string _DueDate;
    public string DueDate
    {
        get { return _DueDate; }
        set { _DueDate = value; }
    }

    private string _ChequeDate;
    public string ChequeDate
    {
        get { return _ChequeDate; }
        set { _ChequeDate = value; }
    }

    private string _CreatedDate;
    public string CreatedDate
    {
        get { return _CreatedDate; }
        set { _CreatedDate = value; }
    }

    private Int32 _ReceiptNo;
    public Int32 ReceiptNo
    {
        get { return _ReceiptNo; }
        set { _ReceiptNo = value; }
    }

    private string _LocalAddress;
    public string LocalAddress
    {
        get { return _LocalAddress; }
        set { _LocalAddress = value; }
    }

    private string _NativeAddress;
    public string NativeAddress
    {
        get { return _NativeAddress; }
        set { _NativeAddress = value; }
    }

    private string _RailLocal;
    public string RailLocal
    {
        get { return _RailLocal; }
        set { _RailLocal = value; }
    }

    private string _RailNative;
    public string RailNative
    {
        get { return _RailNative; }
        set { _RailNative = value; }
    }

    private string _Caste;
    public string Caste
    {
        get { return _Caste; }
        set { _Caste = value; }
    }

    private string _SubCaste;
    public string SubCaste
    {
        get { return _SubCaste; }
        set { _SubCaste = value; }
    }

    private string _Category;
    public string Category
    {
        get { return _Category; }
        set { _Category = value; }
    }

    private string _BirthDate;
    public string BirthDate
    {
        get { return _BirthDate; }
        set { _BirthDate = value; }
    }

    private string _BirthPlace;
    public string BirthPlace
    {
        get { return _BirthPlace; }
        set { _BirthPlace = value; }
    }

    private string _Gender;
    public string Gender
    {
        get { return _Gender; }
        set { _Gender = value; }
    }

    private string _SelfMobile;
    public string SelfMobile
    {
        get { return _SelfMobile; }
        set { _SelfMobile = value; }
    }

    private string _FatherMobile;
    public string FatherMobile
    {
        get { return _FatherMobile; }
        set { _FatherMobile = value; }
    }

    private string _MotherMobile;
    public string MotherMobile
    {
        get { return _MotherMobile; }
        set { _MotherMobile = value; }
    }

    private string _PRNNumber;
    public string PRNNumber
    {
        get { return _PRNNumber; }
        set { _PRNNumber = value; }
    }

    private string _MotherName;

    public string MotherName
    {
        get { return _MotherName; }
        set { _MotherName = value; }
    }

    private string _MotherTongue;

    public string MotherTongue
    {
        get { return _MotherTongue; }
        set { _MotherTongue = value; }
    }

    private string _MSTDate;

    public string MSTDate
    {
        get { return _MSTDate; }
        set { _MSTDate = value; }
    }
    private string _Board;

    public string Board
    {
        get { return _Board; }
        set { _Board = value; }
    }

    private string _School;

    public string School
    {
        get { return _School; }
        set { _School = value; }
    }

    private string _Restrict;

    public string Restrict
    {
        get { return _Restrict; }
        set { _Restrict = value; }
    }

    private string _PassYear;

    public string PassYear
    {
        get { return _PassYear; }
        set { _PassYear = value; }
    }
    private string _SeatNumber;

    public string SeatNumber
    {
        get { return _SeatNumber; }
        set { _SeatNumber = value; }
    }

    private string _Marks;

    public string Marks
    {
        get { return _Marks; }
        set { _Marks = value; }
    }

    private string _Marks1;

    public string Marks1
    {
        get { return _Marks1; }
        set { _Marks1 = value; }
    }
    private string _LCNumber;

    public string LCNumber
    {
        get { return _LCNumber; }
        set { _LCNumber = value; }
    }

    private string _LCDate;

    public string LCDate
    {
        get { return _LCDate; }
        set { _LCDate = value; }
    }

    private string _LeaveDate;

    public string LeaveDate
    {
        get { return _LeaveDate; }
        set { _LeaveDate = value; }
    }

    private string _LeaveReason;

    public string LeaveReason
    {
        get { return _LeaveReason; }
        set { _LeaveReason = value; }
    }
    private string _Remarks;

    public string Remarks
    {
        get { return _Remarks; }
        set { _Remarks = value; }
    }
    private string _Date;

    public string Date
    {
        get { return _Date; }
        set { _Date = value; }
    }
    private Int64 _GroupId;
    public Int64 GroupId { get { return _GroupId; } set { _GroupId = value; } }

    private string _GroupName;

    public string GroupName
    {
        get { return _GroupName; }
        set { _GroupName = value; }
    }

    private string _GroupDescription;

    public string GroupDescription
    {
        get { return _GroupDescription; }
        set { _GroupDescription = value; }
    }

    private string _ColGroupName;

    public string ColGroupName
    {
        get { return _ColGroupName; }
        set { _ColGroupName = value; }
    }

    private string _cloEdit;

    public string cloEdit
    {
        get { return _cloEdit; }
        set { _cloEdit = value; }
    }



    private string _cloDelete;

    public string cloDelete
    {
        get { return _cloDelete; }
        set { _cloDelete = value; }
    }




    private string _cloUser;

    public string cloUser
    {
        get { return _cloUser; }
        set { _cloUser = value; }
    }


    private string _ColGrouDescription;

    public string ColGrouDescription
    {
        get { return _ColGrouDescription; }
        set { _ColGrouDescription = value; }
    }

    private string _ColGroupEdit;

    public string ColGroupEdit
    {
        get { return _ColGroupEdit; }
        set { _ColGroupEdit = value; }
    }

    private string _ColGroupDelete;

    public string ColGroupDelete
    {
        get { return _ColGroupDelete; }
        set { _ColGroupDelete = value; }
    }

    private string _ColGroupShow;

    public string ColGroupShow
    {
        get { return _ColGroupShow; }
        set { _ColGroupShow = value; }
    }


    private Int32 _Colnum;

    public Int32 Colnum
    {
        get { return _Colnum; }
        set { _Colnum = value; }
    }
    private Int32 _Rownum;

    public Int32 Rownum
    {
        get { return _Rownum; }
        set { _Rownum = value; }
    }

    private Int32 _UserCount;

    public Int32 UserCount
    {
        get { return _UserCount; }
        set { _UserCount = value; }
    }
    private string _HighestQualification;

    public string HighestQualification
    {
        get { return _HighestQualification; }
        set { _HighestQualification = value; }
    }
    private string _Email;

    public string Email
    {
        get { return _Email; }
        set { _Email = value; }
    }
    private string _Address;

    public string Address
    {
        get { return _Address; }
        set { _Address = value; }
    }

    private string _UserName;

    public string UserName
    {
        get { return _UserName; }
        set { _UserName = value; }
    }

    private string _Password;

    public string Password
    {
        get { return _Password; }
        set { _Password = value; }
    }


    private decimal _AdmissionFee_a;

    public decimal AdmissionFee_a
    {
        get { return _AdmissionFee_a; }
        set { _AdmissionFee_a = value; }
    }


    private decimal _AdmissionFee_b;

    public decimal AdmissionFee_b
    {
        get { return _AdmissionFee_b; }
        set { _AdmissionFee_b = value; }
    }








    private string _Status;
    public string Status
    {

        get
        {
            return _Status;
        }
        set
        {
            _Status = value;
        }

    }
    private long _UserId;
    public long UserId
    {
        get { return _UserId; }
        set { _UserId = value; }
    }


    private string _ContactNo1;
    public string ContactNo1
    {
        get { return _ContactNo1; }
        set { _ContactNo1 = value; }
    }

    private string _ContactNo2;
    public string ContactNo2
    {
        get { return _ContactNo2; }
        set { _ContactNo2 = value; }
    }

    private string _ContactNo;
    public string ContactNo
    {
        get { return _ContactNo; }
        set { _ContactNo = value; }
    }
    private string _colFirstName;

    public string ColFirstName
    {
        get { return _colFirstName; }
        set { _colFirstName = value; }
    }

    private decimal _calenderfee;

    public decimal calenderfee
    {
        get { return _calenderfee; }
        set { _calenderfee = value; }
    }
    private decimal _monthfee;

    public decimal monthfee
    {
        get { return _monthfee; }
        set { _monthfee = value; }
    }

    private decimal _dancefee;

    public decimal dancefee
    {
        get { return _dancefee; }
        set { _dancefee = value; }
    }

    private decimal _DiscountMonth;

    public decimal DiscountMonth
    {
        get { return _DiscountMonth; }
        set { _DiscountMonth = value; }
    }

    private decimal _audiovisualfee;

    public decimal audiovisualfee
    {
        get { return _audiovisualfee; }
        set { _audiovisualfee = value; }
    }


    private string _colLastName;

    public string ColLastName
    {
        get { return _colLastName; }
        set { _colLastName = value; }
    }
    private string _colHighestQualification;

    public string ColHighestQualification
    {
        get { return _colHighestQualification; }
        set { _colHighestQualification = value; }
    }
    private string _colAddress;

    public string ColAddress
    {
        get { return _colAddress; }
        set { _colAddress = value; }
    }
    private string _colContactNo;

    public string ColContactNo
    {
        get { return _colContactNo; }
        set { _colContactNo = value; }
    }
    private string _colEmail;

    public string ColEmail
    {
        get { return _colEmail; }
        set { _colEmail = value; }
    }
    private string _colUserName;

    public string ColUserName
    {
        get { return _colUserName; }
        set { _colUserName = value; }
    }
    private string _MenuNamee;

    public string MenuName
    {
        get { return _MenuNamee; }
        set { _MenuNamee = value; }
    }

    private string _MenuID;

    public string MenuID
    {
        get { return _MenuID; }
        set { _MenuID = value; }
    }
    private string _ParentID;

    public string ParentID
    {
        get { return _ParentID; }
        set { _ParentID = value; }
    }
    private Int32 _ChildCountD;

    public Int32 ChildCount
    {
        get { return _ChildCountD; }
        set { _ChildCountD = value; }
    }

    private string _Particulars;

    public string Particulars
    {
        get { return _Particulars; }
        set { _Particulars = value; }
    }

    private string _GovtNumber;

    public string GovtNumber
    {
        get { return _GovtNumber; }
        set { _GovtNumber = value; }
    }

    private string _Acadmicyear;

    public string Acadmicyear
    {
        get { return _Acadmicyear; }
        set { _Acadmicyear = value; }
    }

    private Int32 _Phone;
    public Int32 Phone
    {
        get { return _Phone; }
        set { _Phone = value; }
    }

    private Int64 _PhoneData;
    public Int64 PhoneData
    {
        get { return _PhoneData; }
        set { _PhoneData = value; }
    }
    private Int64 _FaxData;
    public Int64 FaxData
    {
        get { return _FaxData; }
        set { _FaxData = value; }
    }

    private Int32 _Fax;
    public Int32 Fax
    {
        get { return _Fax; }
        set { _Fax = value; }
    }

    private string _ServiceTax;

    public string ServiceTax
    {
        get { return _ServiceTax; }
        set { _ServiceTax = value; }
    }
    private string _Rate;

    public string Rate
    {
        get { return _Rate; }
        set { _Rate = value; }
    }
    private string _StudentLink;

    public string StudentLink
    {
        get { return _StudentLink; }
        set { _StudentLink = value; }
    }

    private bool _Isselected;
    public bool Isselected
    {
        get { return _Isselected; }
        set { _Isselected = value; }
    }

    private Int32 _SrNo;

    public Int32 SrNo
    {
        get { return _SrNo; }
        set { _SrNo = value; }
    }

    private string _StudentCode;

    public string StudentCode
    {
        get { return _StudentCode; }
        set { _StudentCode = value; }
    }
    private string _SubjectCode;

    public string SubjectCode
    {
        get { return _SubjectCode; }
        set { _SubjectCode = value; }
    }
    private string _Title;

    public string Title
    {
        get { return _Title; }
        set { _Title = value; }
    }
    private string _Exam;

    public string Exam
    {
        get { return _Exam; }
        set { _Exam = value; }
    }
    private string _Semster;

    public string Semster
    {
        get { return _Semster; }
        set { _Semster = value; }
    }
    private string _MinMarks;

    public string MinMarks
    {
        get { return _MinMarks; }
        set { _MinMarks = value; }
    }
    private string _MaxMarks;

    public string MaxMarks
    {
        get { return _MaxMarks; }
        set { _MaxMarks = value; }
    }
    private Int32 _BatchID;

    public Int32 BatchID
    {
        get { return _BatchID; }
        set { _BatchID = value; }
    }
    private string _ObtainExam;
    public string ObtainExam
    {
        get { return _ObtainExam; }
        set { _ObtainExam = value; }
    }

    private string _Present;
    public string Present
    {
        get { return _Present; }
        set { _Present = value; }
    }

    private string _Period;
    public string Period
    {
        get { return _Period; }
        set { _Period = value; }
    }

    private string _Station;
    public string Station
    {
        get { return _Station; }
        set { _Station = value; }
    }

    private string _StationTo;
    public string StationTo
    {
        get { return _StationTo; }
        set { _StationTo = value; }
    }

    private string _strClass;
    public string strClass
    {
        get { return _strClass; }
        set { _strClass = value; }
    }

    private decimal _MisFee;

    public decimal MisFee
    {
        get { return _MisFee; }
        set { _MisFee = value; }
    }
    private string _ConcessionNo;
    public string ConcessionNo
    {
        get { return _ConcessionNo; }
        set { _ConcessionNo = value; }
    }

    private string _Imagepath;
    public string Imagepath
    {
        get { return _Imagepath; }
        set { _Imagepath = value; }
    }

    private string _InternalMin;
    public string InternalMin
    {
        get { return _InternalMin; }
        set { _InternalMin = value; }
    }

    private string _InternalMax;
    public string InternalMax
    {
        get { return _InternalMax; }
        set { _InternalMax = value; }
    }

    private string _SemesterMin;
    public string SemesterMin
    {
        get { return _SemesterMin; }
        set { _SemesterMin = value; }
    }

    private string _SemesterMax;
    public string SemesterMax
    {
        get { return _SemesterMax; }
        set { _SemesterMax = value; }
    }

    private string _PracticalMin;
    public string PracticalMin
    {
        get { return _PracticalMin; }
        set { _PracticalMin = value; }
    }

    private string _PracticalMax;
    public string PracticalMax
    {
        get { return _PracticalMax; }
        set { _PracticalMax = value; }
    }

    private Boolean _Isgiven;
    public Boolean Isgiven
    {
        get { return _Isgiven; }
        set { _Isgiven = value; }
    }
    private Boolean _Isfilled;
    public Boolean Isfilled
    {
        get { return _Isfilled; }
        set { _Isfilled = value; }
    }

    private string _Remark1;
    public string Remark1
    {
        get { return _Remark1; }
        set { _Remark1 = value; }
    }
    private string _Remark2;
    public string Remark2
    {
        get { return _Remark2; }
        set { _Remark2 = value; }
    }
    private string _Remark3;
    public string Remark3
    {
        get { return _Remark3; }
        set { _Remark3 = value; }
    }

    private string _FilledDate;
    public string FilledDate
    {
        get { return _FilledDate; }
        set { _FilledDate = value; }
    }
    private string _GivenDate;
    public string GivenDate
    {
        get { return _GivenDate; }
        set { _GivenDate = value; }
    }

    private string _EnrollNo;
    public string EnrollNo
    {
        get { return _EnrollNo; }
        set { _EnrollNo = value; }
    }

    private Boolean _Isinternal;

    public Boolean Isinternal
    {
        get { return _Isinternal; }
        set { _Isinternal = value; }
    }

    private Boolean _Issemester;

    public Boolean Issemester
    {
        get { return _Issemester; }
        set { _Issemester = value; }
    }
    private string _CreditPoint;
    public string CreditPoint
    {
        get { return _CreditPoint; }
        set { _CreditPoint = value; }
    }

    private string _InternalMarks;
    public string InternalMarks
    {
        get { return _InternalMarks; }
        set { _InternalMarks = value; }
    }
    private string _SemesterMarks;
    public string SemesterMarks
    {
        get { return _SemesterMarks; }
        set { _SemesterMarks = value; }
    }

    private string _PracticalMarks;
    public string PracticalMarks
    {
        get { return _PracticalMarks; }
        set { _PracticalMarks = value; }
    }

    private string _FirstUnitMin;
    public string FirstUnitMin
    {
        get { return _FirstUnitMin; }
        set { _FirstUnitMin = value; }
    }
    private string _FirstUnitMax;
    public string FirstUnitMax
    {
        get { return _FirstUnitMax; }
        set { _FirstUnitMax = value; }
    }
    private string _SecondUnitMin;
    public string SecondUnitMin
    {
        get { return _SecondUnitMin; }
        set { _SecondUnitMin = value; }
    }
    private string _SecondUnitMax;
    public string SecondUnitMax
    {
        get { return _SecondUnitMax; }
        set { _SecondUnitMax = value; }
    }

    private string _FirstSemesterMin;
    public string FirstSemesterMin
    {
        get { return _FirstSemesterMin; }
        set { _FirstSemesterMin = value; }
    }
    private string _FirstSemesterMax;
    public string FirstSemesterMax
    {
        get { return _FirstSemesterMax; }
        set { _FirstSemesterMax = value; }
    }

    private string _SecondSemesterMin;
    public string SecondSemesterMin
    {
        get { return _SecondSemesterMin; }
        set { _SecondSemesterMin = value; }
    }
    private string _SecondSemesterMax;
    public string SecondSemesterMax
    {
        get { return _SecondSemesterMax; }
        set { _SecondSemesterMax = value; }
    }
    private bool _Isrule;

    public bool Isrule
    {
        get { return _Isrule; }
        set { _Isrule = value; }
    }
    private string _FirstUnitMarks;
    public string FirstUnitMarks
    {
        get { return _FirstUnitMarks; }
        set { _FirstUnitMarks = value; }
    }
    private string _SecondUnitMarks;
    public string SecondUnitMarks
    {
        get { return _SecondUnitMarks; }
        set { _SecondUnitMarks = value; }
    }
    private string _FirstSemMarks;
    public string FirstSemMarks
    {
        get { return _FirstSemMarks; }
        set { _FirstSemMarks = value; }
    }
    private string _SecondSemMarks;
    public string SecondSemMarks
    {
        get { return _SecondSemMarks; }
        set { _SecondSemMarks = value; }
    }

    private string _PE;
    public string PE
    {
        get { return _PE; }
        set { _PE = value; }
    }
    private string _PE1;
    public string PE1
    {
        get { return _PE1; }
        set { _PE1 = value; }
    }
    private string _GRNEW;
    public string GRNEW
    {
        get { return _GRNEW; }
        set { _GRNEW = value; }
    }

    private Int32 _RNONEW;
    public Int32 RNONEW
    {
        get { return _RNONEW; }
        set { _RNONEW = value; }
    }
    private decimal _TotalFeeNEW;
    public decimal TotalFeeNEW
    {
        get { return _TotalFeeNEW; }
        set { _TotalFeeNEW = value; }
    }

    private string _BatchCodeNEW;
    public string BatchCodeNEW
    {
        get { return _BatchCodeNEW; }
        set { _BatchCodeNEW = value; }
    }

    private decimal _PaidFeeNEW;
    public decimal PaidFeeNEW
    {
        get { return _PaidFeeNEW; }
        set { _PaidFeeNEW = value; }
    }


    private decimal _NEWAmount;
    public decimal NEWAmount
    {
        get { return _NEWAmount; }
        set { _NEWAmount = value; }
    }

    private decimal _ReNEWAmount;
    public decimal ReNEWAmount
    {
        get { return _ReNEWAmount; }
        set { _ReNEWAmount = value; }
    }

    private decimal _BalanceFeeNEW;
    public decimal BalanceFeeNEW
    {
        get { return _BalanceFeeNEW; }
        set { _BalanceFeeNEW = value; }
    }
    private decimal _RefundFee;
    public decimal RefundFee
    {
        get { return _RefundFee; }
        set { _RefundFee = value; }
    }
    private string _VoucherNo;
    public string VoucherNo
    {
        get { return _VoucherNo; }
        set { _VoucherNo = value; }
    }
    private decimal _GrandTotalFee;
    public decimal GrandTotalFee
    {
        get { return _GrandTotalFee; }
        set { _GrandTotalFee = value; }
    }

    private decimal _GrandTotalPaidFee;
    public decimal GrandTotalPaidFee
    {
        get { return _GrandTotalPaidFee; }
        set { _GrandTotalPaidFee = value; }
    }

    private decimal _GrandTotalBalanceFee;
    public decimal GrandTotalBalanceFee
    {
        get { return _GrandTotalBalanceFee; }
        set { _GrandTotalBalanceFee = value; }
    }

    private Boolean _IsTransfer;
    public Boolean IsTransfer { get { return _IsTransfer; } set { _IsTransfer = value; } }
    private Boolean _IsCencelled;
    public Boolean IsCencelled { get { return _IsCencelled; } set { _IsCencelled = value; } }

    private Int32 _NO;
    public Int32 NO
    {
        get { return _NO; }
        set { _NO = value; }
    }

    private Int32 _Day;
    public Int32 Day
    {
        get { return _Day; }
        set { _Day = value; }
    }

    private Int32 _Month;
    public Int32 Month
    {
        get { return _Month; }
        set { _Month = value; }
    }

    private decimal _GrandAdmission;
    public decimal GrandAdmission
    {
        get { return _GrandAdmission; }
        set { _GrandAdmission = value; }
    }
    private decimal _GrandTuition;
    public decimal GrandTuition
    {
        get { return _GrandTuition; }
        set { _GrandTuition = value; }
    }
    private decimal _GrandTermI;
    public decimal GrandTermI
    {
        get { return _GrandTermI; }
        set { _GrandTermI = value; }
    }
    private decimal _GrandTermII;
    public decimal GrandTermII
    {
        get { return _GrandTermII; }
        set { _GrandTermII = value; }
    }
    private decimal _GrandComputer;
    public decimal GrandComputer
    {
        get { return _GrandComputer; }
        set { _GrandComputer = value; }
    }
    private decimal _GrandOther;
    public decimal GrandOther
    {
        get { return _GrandOther; }
        set { _GrandOther = value; }
    }

    private string _DDOMinMarks;
    public string DDOMinMarks
    {
        get { return _DDOMinMarks; }
        set { _DDOMinMarks = value; }
    }

    private string _DDOMaxMarks;
    public string DDOMaxMarks
    {
        get { return _DDOMaxMarks; }
        set { _DDOMaxMarks = value; }
    }

    private string _SSMinMarks;
    public string SSMinMarks
    {
        get { return _SSMinMarks; }
        set { _SSMinMarks = value; }
    }
    private string _SSMaxMarks;
    public string SSMaxMarks
    {
        get { return _SSMaxMarks; }
        set { _SSMaxMarks = value; }
    }

    private string _UTMinMarks;
    public string UTMinMarks
    {
        get { return _UTMinMarks; }
        set { _UTMinMarks = value; }
    }
    private string _UTMaxMarks;
    public string UTMaxMarks
    {
        get { return _UTMaxMarks; }
        set { _UTMaxMarks = value; }
    }

    private string _PROMinMarks;
    public string PROMinMarks
    {
        get { return _PROMinMarks; }
        set { _PROMinMarks = value; }
    }
    private string _PROMaxMarks;
    public string PROMaxMarks
    {
        get { return _PROMaxMarks; }
        set { _PROMaxMarks = value; }
    }
    private string _PRACMinMarks;
    public string PRACMinMarks
    {
        get { return _PRACMinMarks; }
        set { _PRACMinMarks = value; }
    }
    private string _PRACMaxMarks;
    public string PRACMaxMarks
    {
        get { return _PRACMaxMarks; }
        set { _PRACMaxMarks = value; }
    }

    private string _WRTMinMarks;
    public string WRTMinMarks
    {
        get { return _WRTMinMarks; }
        set { _WRTMinMarks = value; }
    }
    private string _WRTMaxMarks;
    public string WRTMaxMarks
    {
        get { return _WRTMaxMarks; }
        set { _WRTMaxMarks = value; }
    }
    private string _ORALMinMarks;
    public string ORALMinMarks
    {
        get { return _ORALMinMarks; }
        set { _ORALMinMarks = value; }
    }
    private string _ORALMaxMarks;
    public string ORALMaxMarks
    {
        get { return _ORALMaxMarks; }
        set { _ORALMaxMarks = value; }
    }

    private string _OWMinMarks;
    public string OWMinMarks
    {
        get { return _OWMinMarks; }
        set { _OWMinMarks = value; }
    }
    private string _OWMaxMarks;
    public string OWMaxMarks
    {
        get { return _OWMaxMarks; }
        set { _OWMaxMarks = value; }
    }

    private string _ACMinMarks;
    public string ACMinMarks
    {
        get { return _ACMinMarks; }
        set { _ACMinMarks = value; }
    }
    private string _ACMaxMarks;
    public string ACMaxMarks
    {
        get { return _ACMaxMarks; }
        set { _ACMaxMarks = value; }
    }

    private string _TOBMinMarks;
    public string TOBMinMarks
    {
        get { return _TOBMinMarks; }
        set { _TOBMinMarks = value; }
    }
    private string _TOBMaxMarks;
    public string TOBMaxMarks
    {
        get { return _TOBMaxMarks; }
        set { _TOBMaxMarks = value; }
    }

    private string _HCWMinMarks;
    public string HCWMinMarks
    {
        get { return _HCWMinMarks; }
        set { _HCWMinMarks = value; }
    }
    private string _HCWMaxMarks;
    public string HCWMaxMarks
    {
        get { return _HCWMaxMarks; }
        set { _HCWMaxMarks = value; }
    }


    private string _OTHMinMarks;
    public string OTHMinMarks
    {
        get { return _OTHMinMarks; }
        set { _OTHMinMarks = value; }
    }
    private string _OTHMaxMarks;
    public string OTHMaxMarks
    {
        get { return _OTHMaxMarks; }
        set { _OTHMaxMarks = value; }
    }

    private string _THEMinMarks;
    public string THEMinMarks
    {
        get { return _THEMinMarks; }
        set { _THEMinMarks = value; }
    }
    private string _THEMaxMarks;
    public string THEMaxMarks
    {
        get { return _THEMaxMarks; }
        set { _THEMaxMarks = value; }
    }

    private string _OPMinMarks;
    public string OPMinMarks
    {
        get { return _OPMinMarks; }
        set { _OPMinMarks = value; }
    }
    private string _OPMaxMarks;
    public string OPMaxMarks
    {
        get { return _OPMaxMarks; }
        set { _OPMaxMarks = value; }
    }


    private string _ISBN;
    public string ISBN
    {
        get { return _ISBN; }
        set { _ISBN = value; }
    }
    private string _Author;
    public string Author
    {
        get { return _Author; }
        set { _Author = value; }
    }
    private string _BookName;
    public string BookName
    {
        get { return _BookName; }
        set { _BookName = value; }
    }

    //private string _Category;
    //public string Category
    //{
    //    get { return _Category; }
    //    set { _Category = value; }
    //}
    private string _PublishYear;
    public string PublishYear
    {
        get { return _PublishYear; }
        set { _PublishYear = value; }
    }
    private string _Quantity;
    public string Quantity
    {
        get { return _Quantity; }
        set { _Quantity = value; }
    }
    private string _Publication;
    public string Publication
    {
        get { return _Publication; }
        set { _Publication = value; }
    }

    private string _UniformType;

    public string UniformType
    {
        get { return _UniformType; }
        set { _UniformType = value; }
    }
    private string _BookType;

    public string BookType
    {
        get { return _BookType; }
        set { _BookType = value; }
    }


    private int _UniformSet;

    public int UniformSet
    {
        get { return _UniformSet; }
        set { _UniformSet = value; }
    }

    private decimal _UniformFee;

    public decimal UniformFee
    {
        get { return _UniformFee; }
        set { _UniformFee = value; }
    }

    private Int32 _BookSet;

    public Int32 BookSet
    {
        get { return _BookSet; }
        set { _BookSet = value; }
    }
    private string _BookFee;

    public string BookFee
    {
        get { return _BookFee; }
        set { _BookFee = value; }
    }

    private string _FatherOccupation;

    public string FatherOccupation
    {
        get { return _FatherOccupation; }
        set { _FatherOccupation = value; }
    }
    private string _MotherOccupation;

    public string MotherOccupation
    {
        get { return _MotherOccupation; }
        set { _MotherOccupation = value; }
    }
    private string _EmailAddress;

    public string EmailAddress
    {
        get { return _EmailAddress; }
        set { _EmailAddress = value; }
    }

    private string _Height;

    public string Height
    {
        get { return _Height; }
        set { _Height = value; }
    }

    private string _Weight;

    public string Weight
    {
        get { return _Weight; }
        set { _Weight = value; }
    }



    private string _DDO;
    public string DDO
    {
        get { return _DDO; }
        set { _DDO = value; }
    }

    private string _DDO1;
    public string DDO1
    {
        get { return _DDO1; }
        set { _DDO1 = value; }
    }
    private string _SS;
    public string SS
    {
        get { return _SS; }
        set { _SS = value; }
    }

    private string _UT;
    public string UT
    {
        get { return _UT; }
        set { _UT = value; }
    }

    private string _PRO;
    public string PRO
    {
        get { return _PRO; }
        set { _PRO = value; }
    }
    private string _PRO1;
    public string PRO1
    {
        get { return _PRO1; }
        set { _PRO1 = value; }

    }

    private string _PRACT;
    public string PRACT
    {
        get { return _PRACT; }
        set { _PRACT = value; }
    }

    private string _ORAL;
    public string ORAL
    {
        get { return _ORAL; }
        set { _ORAL = value; }
    }
    private string _ORAL1;
    public string ORAL1
    {
        get { return _ORAL1; }
        set { _ORAL1 = value; }
    }
    private string _WRT;
    public string WRT
    {
        get { return _WRT; }
        set { _WRT = value; }
    }

    private string _AC;
    public string AC
    {
        get { return _AC; }
        set { _AC = value; }
    }
    private string _AC1;
    public string AC1
    {
        get { return _AC1; }
        set { _AC1 = value; }
    }
    private string _TOB;
    public string TOB
    {
        get { return _TOB; }
        set { _TOB = value; }
    }
    private string _TOB1;
    public string TOB1
    {
        get { return _TOB1; }
        set { _TOB1 = value; }
    }
    private string _HCW;
    public string HCW
    {
        get { return _HCW; }
        set { _HCW = value; }
    }

    private string _HCW1;
    public string HCW1
    {
        get { return _HCW1; }
        set { _HCW1 = value; }
    }

    private string _OTH;
    public string OTH
    {
        get { return _OTH; }
        set { _OTH = value; }
    }
    private string _OTH1;
    public string OTH1
    {
        get { return _OTH1; }
        set { _OTH1 = value; }
    }

    private string _THE;
    public string THE
    {
        get { return _THE; }
        set { _THE = value; }
    }
    private string _THE1;
    public string THE1
    {
        get { return _THE1; }
        set { _THE1 = value; }
    }

    private string _OW;
    public string OW
    {
        get { return _OW; }
        set { _OW = value; }
    }
    private string _OW1;
    public string OW1
    {
        get { return _OW1; }
        set { _OW1 = value; }

    }

    private string _grades;
    public string grades
    {
        get { return _grades; }
        set { _grades = value; }
    }

    private string _grades1;
    public string grades1
    {
        get { return _grades1; }
        set { _grades1 = value; }
    }

    private string _AccountNo;
    public string AccountNo
    {
        get { return _AccountNo; }
        set { _AccountNo = value; }
    }


    private decimal _Opening;
    public decimal Opening
    {
        get { return _Opening; }
        set { _Opening = value; }
    }

    private decimal _Closing;
    public decimal Closing
    {
        get { return _Closing; }
        set { _Closing = value; }
    }
    private Int32 _AccountId;
    public Int32 AccountId
    {
        get { return _AccountId; }
        set { _AccountId = value; }
    }

    private string _IFSC;
    public string IFSC
    {
        get { return _IFSC; }
        set { _IFSC = value; }
    }
    private string _AccountType;
    public string AccountType
    {
        get { return _AccountType; }
        set { _AccountType = value; }
    }

    private decimal _Amount;
    public decimal Amount
    {
        get { return _Amount; }
        set { _Amount = value; }
    }

    private string _TransType;
    public string TransType
    {
        get { return _TransType; }
        set { _TransType = value; }
    }

    private string _TransMode;
    public string TransMode
    {
        get { return _TransMode; }
        set { _TransMode = value; }
    }

    private string[,] _FeeTypeArray;
    public string[,] FeeTypeArray
    {
        get { return _FeeTypeArray; }
        set { _FeeTypeArray = value; }
    }

    private string _Workbook_name;
    public string Workbook_name
    {
        get { return _Workbook_name; }
        set { _Workbook_name = value; }
    }
    private string _Notebook_name;
    public string Notebook_name
    {
        get { return _Notebook_name; }
        set { _Notebook_name = value; }
    }
    private string _page;

    public string page
    {
        get { return _page; }
        set { _page = value; }
    }
    private Int32 _type;

    public Int32 type
    {
        get { return _type; }
        set { _type = value; }
    }
    private string _Notebook_ID;

    public string Notebook_ID
    {
        get { return _Notebook_ID; }
        set { _Notebook_ID = value; }
    }
    private string _Workbook_ID;

    public string Workbook_ID
    {
        get { return _Workbook_ID; }
        set { _Workbook_ID = value; }
    }

    private string _NotebookRate;

    public string NotebookRate
    {
        get { return _NotebookRate; }
        set { _NotebookRate = value; }
    }
    private string _NoteBookName;

    public string NoteBookName
    {
        get { return _NoteBookName; }
        set { _NoteBookName = value; }
    }
    private string _NoteBook_quantity;

    public string NoteBook_quantity
    {
        get { return _NoteBook_quantity; }
        set { _NoteBook_quantity = value; }
    }
    private string _WorkBook_quantity;

    public string WorkBook_quantity
    {
        get { return _WorkBook_quantity; }
        set { _WorkBook_quantity = value; }
    }

    private Int32 _Jun;

    public Int32 Jun
    {
        get { return _Jun; }
        set { _Jun = value; }
    }
    private Int32 _July;

    public Int32 July
    {
        get { return _July; }
        set { _July = value; }
    }
    private Int32 _Aug;

    public Int32 Aug
    {
        get { return _Aug; }
        set { _Aug = value; }
    }
    private Int32 _Sep;

    public Int32 Sep
    {
        get { return _Sep; }
        set { _Sep = value; }
    }
    private Int32 _Oct;

    public Int32 Oct
    {
        get { return _Oct; }
        set { _Oct = value; }
    }
    private Int32 _Nov;

    public Int32 Nov
    {
        get { return _Nov; }
        set { _Nov = value; }
    }
    private Int32 _Dec;

    public Int32 Dec
    {
        get { return _Dec; }
        set { _Dec = value; }
    }
    private Int32 _Jan;

    public Int32 Jan
    {
        get { return _Jan; }
        set { _Jan = value; }
    }
    private Int32 _Feb;

    public Int32 Feb
    {
        get { return _Feb; }
        set { _Feb = value; }
    }
    private Int32 _March;

    public Int32 March
    {
        get { return _March; }
        set { _March = value; }
    }
    private Int32 _April;

    public Int32 April
    {
        get { return _April; }
        set { _April = value; }
    }

    private string _Access;

    public string Access
    {
        get { return _Access; }
        set { _Access = value; }
    }
    private string _WorkFlow;

    public string WorkFlow
    {
        get { return _WorkFlow; }
        set { _WorkFlow = value; }
    }

    private string _Time;

    public string Time
    {
        get { return _Time; }
        set { _Time = value; }
    }

    private string _Total_Workbook;

    public string Total_Workbook
    {
        get { return _Total_Workbook; }
        set { _Total_Workbook = value; }
    }

    private string _Total_notebook;

    public string Total_notebook
    {
        get { return _Total_notebook; }
        set { _Total_notebook = value; }
    }

    private string[] _Arrparticular;

    public string[] Arrparticular
    {
        get { return _Arrparticular; }
        set { _Arrparticular = value; }
    }
    private string[] _ArrAmount;

    public string[] ArrAmount
    {
        get { return _ArrAmount; }
        set { _ArrAmount = value; }
    }

    private decimal _fund;

    public decimal Fund
    {
        get { return _fund; }
        set { _fund = value; }
    }

    private string _Guardian_Name;

    public string Guardian_Name
    {
        get { return _Guardian_Name; }
        set { _Guardian_Name = value; }
    }

    private string _Blood_Gr;

    public string Blood_Gr
    {
        get { return _Blood_Gr; }
        set { _Blood_Gr = value; }
    }
    private string _Education;

    public string Education
    {
        get { return _Education; }
        set { _Education = value; }
    }
    private string _Occupation;

    public string Occupation
    {
        get { return _Occupation; }
        set { _Occupation = value; }
    }
    private string _Tele_No;

    public string Tele_No
    {
        get { return _Tele_No; }
        set { _Tele_No = value; }
    }
    private string _Rel_Pupil;

    public string Rel_Pupil
    {
        get { return _Rel_Pupil; }
        set { _Rel_Pupil = value; }
    }

    private string _Is_Handicap;

    public string Is_Handicap
    {
        get { return _Is_Handicap; }
        set { _Is_Handicap = value; }
    }
    private string _Handicap_Des;

    public string Handicap_Des
    {
        get { return _Handicap_Des; }
        set { _Handicap_Des = value; }
    }
    private string _Is_BPL;

    public string Is_BPL
    {
        get { return _Is_BPL; }
        set { _Is_BPL = value; }
    }
    private string _Month_String;

    public string Month_String
    {
        get { return _Month_String; }
        set { _Month_String = value; }
    }

    private string _BPL_No;

    public string BPL_No
    {
        get { return _BPL_No; }
        set { _BPL_No = value; }
    }
    private string _Retion_C_C;

    public string Retion_C_C
    {
        get { return _Retion_C_C; }
        set { _Retion_C_C = value; }
    }
    private string _Other_G_Name;

    public string Other_G_Name
    {
        get { return _Other_G_Name; }
        set { _Other_G_Name = value; }
    }
    private string _Other_G_Tele;

    public string Other_G_Tele
    {
        get { return _Other_G_Tele; }
        set { _Other_G_Tele = value; }
    }

    private Int32 _May;

    public Int32 May
    {
        get { return _May; }
        set { _May = value; }
    }

    private string _Father_Qualification;

    public string Father_Qualification
    {
        get { return _Father_Qualification; }
        set { _Father_Qualification = value; }
    }

    private string _Mother_Qualification;

    public string Mother_Qualification
    {
        get { return _Mother_Qualification; }
        set { _Mother_Qualification = value; }
    }
    private string _Father_Email_Address;

    public string Father_Email_Address
    {
        get { return _Father_Email_Address; }
        set { _Father_Email_Address = value; }
    }

    private string _Mother_Email_Address;

    public string Mother_Email_Address
    {
        get { return _Mother_Email_Address; }
        set { _Mother_Email_Address = value; }
    }

    private string _Father_Office_Address;

    public string Father_Office_Address
    {
        get { return _Father_Office_Address; }
        set { _Father_Office_Address = value; }
    }

    private string _Mother_Office_Address;

    public string Mother_Office_Address
    {
        get { return _Mother_Office_Address; }
        set { _Mother_Office_Address = value; }
    }

    private string _Pincode;

    public string Pincode
    {
        get { return _Pincode; }
        set { _Pincode = value; }
    }

    private string _City;

    public string City
    {
        get { return _City; }
        set { _City = value; }
    }

    private string _Religion;

    public string Religion
    {
        get { return _Religion; }
        set { _Religion = value; }
    }

    private string _First_Sibling_Name;

    public string First_Sibling_Name
    {
        get { return _First_Sibling_Name; }
        set { _First_Sibling_Name = value; }
    }

    private string _First_Sibling_Relation;

    public string First_Sibling_Relation
    {
        get { return _First_Sibling_Relation; }
        set { _First_Sibling_Relation = value; }
    }

    private string _First_Sibling_Std;

    public string First_Sibling_Std
    {
        get { return _First_Sibling_Std; }
        set { _First_Sibling_Std = value; }
    }

    private string _Second_Sibling_Name;

    public string Second_Sibling_Name
    {
        get { return _Second_Sibling_Name; }
        set { _Second_Sibling_Name = value; }
    }

    private string _Second_Sibling_Std;

    public string Second_Sibling_Std
    {
        get { return _Second_Sibling_Std; }
        set { _Second_Sibling_Std = value; }
    }

    private string _Second_Sibling_Relation;

    public string Second_Sibling_Relation
    {
        get { return _Second_Sibling_Relation; }
        set { _Second_Sibling_Relation = value; }
    }

    private string _Medium;

    public string Medium
    {
        get { return _Medium; }
        set { _Medium = value; }
    }

    private string _StdPassed;

    public string StdPassed
    {
        get { return _StdPassed; }
        set { _StdPassed = value; }
    }
    private string _ActivityID;

    public string ActivityID
    {
        get { return _ActivityID; }
        set { _ActivityID = value; }
    }

    private int _GroupId1;

    public int GroupId1
    {
        get { return _GroupId1; }
        set { _GroupId1 = value; }
    }
    private string _GroupName1;

    public string GroupName1
    {
        get { return _GroupName1; }
        set { _GroupName1 = value; }
    }
    private string _GroupDescription1;

    public string GroupDescription1
    {
        get { return _GroupDescription1; }
        set { _GroupDescription1 = value; }
    }
    private int _GroupMemberId;

    public int GroupMemberId
    {
        get { return _GroupMemberId; }
        set { _GroupMemberId = value; }
    }
    private string _GroupMemberName;

    public string GroupMemberName
    {
        get { return _GroupMemberName; }
        set { _GroupMemberName = value; }
    }
    private string _GroupMemberPhoneNo;

    public string GroupMemberPhoneNo
    {
        get { return _GroupMemberPhoneNo; }
        set { _GroupMemberPhoneNo = value; }
    }
    private String _GroupMemberEmail;

    public String GroupMemberEmail
    {
        get { return _GroupMemberEmail; }
        set { _GroupMemberEmail = value; }
    }
    private string _AtktExamAttempt;

    public string AtktExamAttempt
    {
        get { return _AtktExamAttempt; }
        set { _AtktExamAttempt = value; }
    }
    private string _MenuID1;

    public string MenuID1
    {
        get { return _MenuID1; }
        set { _MenuID1 = value; }
    }


    //entities made by sagar

    private int _DanceCode;

    public int DanceCode
    {
        get { return _DanceCode; }
        set { _DanceCode = value; }
    }


    private int _MaximumStudent;

    public int MaximumStudent
    {
        get { return _MinimumStudent; }
        set { _MinimumStudent = value; }
    }
    private int _MinimumStudent;

    public int MinimumStudent
    {
        get { return _MinimumStudent; }
        set { _MinimumStudent = value; }
    }
    private string _DanceType;

    public string DanceType
    {
        get { return _DanceType; }
        set { _DanceType = value; }
    }

    private decimal _DanceFee;

    public decimal DanceFee
    {
        get { return _DanceFee; }
        set { _DanceFee = value; }
    }
    private int _alternateno;

    public int Alternateno
    {
        get { return _alternateno; }
        set { _alternateno = value; }
    }
    private string _FaxNo;

    public string FaxNo
    {
        get { return _FaxNo; }
        set { _FaxNo = value; }
    }
    //shaheen
    //bus buisness entitees
    private string _BusNo;

    public string BusNo
    {
        get { return _BusNo; }
        set { _BusNo = value; }
    }

    private string _LicenseNo;

    public string LicenseNo
    {
        get { return _LicenseNo; }
        set { _LicenseNo = value; }
    }

    private string _AgencyName;

    public string AgencyName
    {
        get { return _AgencyName; }
        set { _AgencyName = value; }
    }

    private string _DriverName;

    public string DriverName
    {
        get { return _DriverName; }
        set { _DriverName = value; }
    }

    private Int64 _DriverMobile;

    public Int64 DriverMobile
    {
        get { return _DriverMobile; }
        set { _DriverMobile = value; }
    }

    private string _HelperName;

    public string HelperName
    {
        get { return _HelperName; }
        set { _HelperName = value; }
    }

    private Int64 _HelperMobile;

    public Int64 HelperMobile
    {
        get { return _HelperMobile; }
        set { _HelperMobile = value; }
    }

    private string _Source;

    public string Source
    {
        get { return _Source; }
        set { _Source = value; }
    }

    private string _Destination;

    public string Destination
    {
        get { return _Destination; }
        set { _Destination = value; }
    }

    //
    private string _Code;

    public string Code
    {
        get { return _Code; }
        set { _Code = value; }
    }

    private int _num;

    public int num
    {
        get { return _num; }
        set { _num = value; }
    }

    // Uniform Type

    private string _uniform;

    public string uniform
    {
        get { return _uniform; }
        set { _uniform = value; }
    }

    private string _Size;

    public string Size
    {
        get { return _Size; }
        set { _Size = value; }
    }

    private decimal _NewAmount;
    public decimal NewAmount
    {
        get { return _NewAmount; }
        set { _NewAmount = value; }
    }

    private decimal _RenewAmount;
    public decimal RenewAmount
    {
        get { return _RenewAmount; }
        set { _RenewAmount = value; }
    }

    private decimal _balanceamount;
    public decimal balanceamount
    {
        get { return _balanceamount; }
        set { _balanceamount = value; }
    }

    private decimal _schoolactivity;
    public decimal schoolactivity
    {
        get { return _schoolactivity; }
        set { _schoolactivity = value; }
    }

    private decimal _Grandschoolactivity;
    public decimal Grandschoolactivity
    {
        get { return _Grandschoolactivity; }
        set { _Grandschoolactivity = value; }
    }

    private decimal _sports;
    public decimal sports
    {
        get { return _sports; }
        set { _sports = value; }
    }

    private decimal _Grandsport;

    public decimal Grandsport
    {
        get { return _Grandsport; }
        set { _Grandsport = value; }
    }

    private decimal _bookfees;
    public decimal bookfees
    {
        get { return _bookfees; }
        set { _bookfees = value; }
    }

    private decimal _Grandbookfees;
    public decimal Grandbookfees
    {
        get { return _Grandbookfees; }
        set { _Grandbookfees = value; }
    }

    private decimal _Noofmonth;
    public decimal Noofmonth
    {
        get { return _Noofmonth; }
        set { _Noofmonth = value; }
    }

    //Greensheet pre-primary

    private string _UNM;
    public string UNM
    {
        get { return _UNM; }
        set { _UNM = value; }
    }

    private string _BHR;
    public string BHR
    {
        get { return _BHR; }
        set { _BHR = value; }
    }

    private string _SBM;
    public string SBM
    {
        get { return _SBM; }
        set { _SBM = value; }
    }

    private string _ATD;
    public string ATD
    {
        get { return _ATD; }
        set { _ATD = value; }
    }

    private string _DayStatus;
    public string DayStatus
    {
        get { return _DayStatus; }
        set { _DayStatus = value; }
    }

    private Int32 _RollNumber1;

    public Int32 RollNumber1
    {
        get { return _RollNumber1; }
        set { _RollNumber1 = value; }
    }

    private string _StudentCode1;

    public string StudentCode1
    {
        get { return _StudentCode1; }
        set { _StudentCode1 = value; }
    }

    private string _Name1;

    public string Name1
    {
        get { return _Name1; }
        set { _Name1 = value; }
    }

    private string _BatchCode1;

    public string BatchCode1
    {
        get { return _BatchCode1; }
        set { _BatchCode1 = value; }
    }

    private string _GRNumber1;

    public string GRNumber1
    {
        get { return _GRNumber1; }
        set { _GRNumber1 = value; }
    }

    private Int32 _Bill_No;
    public Int32 Bill_No
    {
        get { return _Bill_No; }
        set { _Bill_No = value; }
    }



    private string _CompanyAddress;
    public string CompanyAddress
    {
        get { return _CompanyAddress; }
        set { _CompanyAddress = value; }
    }

    private string _CollgCode;

    public string CollgCode
    {
        get { return _CollgCode; }
        set { _CollgCode = value; }
    }
    private string _DD;
    public string DD
    {
        get { return _DD; }
        set { _DD = value; }

    }
    private string _FatherMail;

    public string FatherMail
    {
        get { return _FatherMail; }
        set { _FatherMail = value; }
    }
    private string _Arrival_AMPM;
    public string Arrival_AMPM
    {
        get { return _Arrival_AMPM; }
        set { _Arrival_AMPM = value; }
    }
    private string _Departure_AMPM;
    public string Departure_AMPM
    {
        get { return _Departure_AMPM; }
        set { _Departure_AMPM = value; }
    }
    private Int32 _Company_Expense_Code;

    public Int32 Company_Expense_Code
    {
        get { return _Company_Expense_Code; }
        set { _Company_Expense_Code = value; }
    }
    private decimal _PreviousTotalPaidFee;

    public decimal PreviousTotalPaidFee
    {
        get { return _PreviousTotalPaidFee; }
        set { _PreviousTotalPaidFee = value; }
    }
    private decimal _totalbounce;

    public decimal totalbounce
    {
        get { return _totalbounce; }
        set { _totalbounce = value; }
    }
    private Int32 _Is_BillPaid_UnPaid;

    public Int32 Is_BillPaid_UnPaid
    {
        get { return _Is_BillPaid_UnPaid; }
        set { _Is_BillPaid_UnPaid = value; }
    }
    private string _Is_BillPaid_UnPaid1;

    public string Is_BillPaid_UnPaid1
    {
        get { return _Is_BillPaid_UnPaid1; }
        set { _Is_BillPaid_UnPaid1 = value; }
    }
    private string _PNRStatus;
    public string PNRStatus
    {
        get { return _PNRStatus; }
        set { _PNRStatus = value; }
    }
    private string _PERCENT;
    public string PERCENT
    {
        get { return _PERCENT; }
        set { _PERCENT = value; }
    }
    private string _result;
    public string result
    {
        get { return _result; }
        set { _result = value; }
    }
    private string _Bill_Invoice_No;
    public string Bill_Invoice_No
    {
        get { return _Bill_Invoice_No; }
        set { _Bill_Invoice_No = value; }
    }

    private string _CompanyExpense_Name;
    public string CompanyExpense_Name
    {
        get { return _CompanyExpense_Name; }
        set { _CompanyExpense_Name = value; }
    }
    private string _strClass1;
    public string strClass1
    {
        get { return _strClass1; }
        set { _strClass1 = value; }
    }

    private decimal _TermFee1;

    public decimal TermFee1
    {
        get { return _TermFee1; }
        set { _TermFee1 = value; }
    }

    private Int32 _Duration;
    public Int32 Duration
    {
        get { return _Duration; }
        set { _Duration = value; }
    }

    private Int32 _Busmonth;
    public Int32 Busmonth
    {
        get { return _Busmonth; }
        set { _Busmonth = value; }
    }

    private decimal _Busfee;
    public decimal Busfee
    {
        get { return _Busfee; }
        set { _Busfee = value; }
    }

    private Int32 _Computermonth;
    public Int32 Computermonth
    {
        get { return _Computermonth; }
        set { _Computermonth = value; }
    }

    private string _Classname;
    public string Classname
    {
        get { return _Classname; }
        set { _Classname = value; }
    }

    private Int32 _TuitionMonth;
    public Int32 TuitionMonth
    {
        get { return _TuitionMonth; }
        set { _TuitionMonth = value; }
    }

    private Int32 _Dancemonth;
    public Int32 Dancemonth
    {
        get { return _Dancemonth; }
        set { _Dancemonth = value; }
    }

    private Int32 _isbounced;

    public Int32 isbounced
    {
        get { return _isbounced; }
        set { _isbounced = value; }
    }

    private double _AmountToPay;

    public double AmountToPay
    {
        get { return _AmountToPay; }
        set { _AmountToPay = value; }
    }

    private string _Expenditure_Type;

    public string Expenditure_Type
    {
        get { return _Expenditure_Type; }
        set { _Expenditure_Type = value; }
    }

    private Int32 _Order_ID_nb;
    public Int32 Order_ID_nb
    {
        get { return _Order_ID_nb; }
        set { _Order_ID_nb = value; }
    }

    private Int32 _Order_ID_wb;
    public Int32 Order_ID_wb
    {
        get { return _Order_ID_wb; }
        set { _Order_ID_wb = value; }
    }

    private decimal _GrandDiscount;
    public decimal GrandDiscount
    {
        get { return _GrandDiscount; }
        set { _GrandDiscount = value; }
    }

    private decimal _GrandPaid;
    public decimal GrandPaid
    {
        get { return _GrandPaid; }
        set { _GrandPaid = value; }
    }

    private decimal _GrandBalance;
    public decimal GrandBalance
    {
        get { return _GrandBalance; }
        set { _GrandBalance = value; }
    }

    private decimal _GrandTotal;
    public decimal GrandTotal
    {
        get { return _GrandTotal; }
        set { _GrandTotal = value; }
    }

    private decimal _Schoolfund;
    public decimal Schoolfund
    {
        get { return _Schoolfund; }
        set { _Schoolfund = value; }
    }

    private decimal _GrandSchoolfund;
    public decimal GrandSchoolfund
    {
        get { return _GrandSchoolfund; }
        set { _GrandSchoolfund = value; }
    }

    private string _StartTime;
    public string StartTime
    {
        get { return _StartTime; }
        set { _StartTime = value; }
    }

    private string _EndTime;
    public string EndTime
    {
        get { return _EndTime; }
        set { _EndTime = value; }
    }

    private string _Monday;
    public string Monday
    {
        get { return _Monday; }
        set { _Monday = value; }
    }

    private string _Tuesday;
    public string Tuesday
    {
        get { return _Tuesday; }
        set { _Tuesday = value; }
    }

    private string _Wednesday;
    public string Wednesday
    {
        get { return _Wednesday; }
        set { _Wednesday = value; }
    }

    private string _Thursday;
    public string Thursday
    {
        get { return _Thursday; }
        set { _Thursday = value; }
    }

    private string _Friday;
    public string Friday
    {
        get { return _Friday; }
        set { _Friday = value; }
    }

    private string _Saturday;
    public string Saturday
    {
        get { return _Saturday; }
        set { _Saturday = value; }
    }

    private decimal _GrandMaterialCharge;
    public decimal GrandMaterialCharge
    {
        get { return _GrandMaterialCharge; }
        set { _GrandMaterialCharge = value; }
    }

    private decimal _BookFee1;
    public decimal BookFee1
    {
        get { return _BookFee1; }
        set { _BookFee1 = value; }
    }

    private string _ExamType;
    public string ExamType
    {
        get { return _ExamType; }
        set { _ExamType = value; }
    }

    private decimal _ExamFee;
    public decimal ExamFee
    {
        get { return _ExamFee; }
        set { _ExamFee = value; }
    }

    private decimal _Charitablefee;
    public decimal Charitablefee
    {
        get { return _Charitablefee; }
        set { _Charitablefee = value; }
    }

    private decimal _InstallmentFee;
    public decimal InstallmentFee
    {
        get { return _InstallmentFee; }
        set { _InstallmentFee = value; }
    }

    private string _BloodGroup;
    public string BloodGroup
    {
        get { return _BloodGroup; }
        set { _BloodGroup = value; }
    }

    private decimal _GrandExam;
    public decimal GrandExam
    {
        get { return _GrandExam; }
        set { _GrandExam = value; }
    }

    private decimal _GrandDance;
    public decimal GrandDance
    {
        get { return _GrandDance; }
        set { _GrandDance = value; }
    }

    private decimal _GrandBus;
    public decimal GrandBus
    {
        get { return _GrandBus; }
        set { _GrandBus = value; }
    }

    private decimal _Arrears;
    public decimal Arrears
    {
        get { return _Arrears; }
        set { _Arrears = value; }
    }

    private decimal _BMonthfee;
    public decimal BMonthfee
    {
        get { return _BMonthfee; }
        set { _BMonthfee = value; }
    }

    private decimal _BTermFee;
    public decimal BTermFee
    {
        get { return _BTermFee; }
        set { _BTermFee = value; }
    }

    private decimal _BExamFee;
    public decimal BExamFee
    {
        get { return _BExamFee; }
        set { _BExamFee = value; }
    }

    private decimal _BTotalFee;
    public decimal BTotalFee
    {
        get { return _BTotalFee; }
        set { _BTotalFee = value; }
    }


    private decimal _BComputerFee;
    public decimal BComputerFee
    {
        get { return _BComputerFee; }
        set { _BComputerFee = value; }
    }

    //private string _ExamType;
    //public string ExamType
    //{
    //    get { return _ExamType; }
    //    set { _ExamType = value; }
    //}

    private string _ExamType1;
    public string ExamType1
    {
        get { return _ExamType1; }
        set { _ExamType1 = value; }
    }

    private string _ExamType2;
    public string ExamType2
    {
        get { return _ExamType2; }
        set { _ExamType2 = value; }
    }

    private decimal _ComputerDuration;
    public decimal ComputerDuration
    {
        get { return _ComputerDuration; }
        set { _ComputerDuration = value; }
    }

    private decimal _LateFee;
    public decimal LateFee
    {
        get { return _LateFee; }
        set { _LateFee = value; }
    }

    private string _UniformType2;
    public string UniformType2
    {
        get { return _UniformType2; }
        set { _UniformType2 = value; }
    }

    private int _UniformSet2;
    public int UniformSet2
    {
        get { return _UniformSet2; }
        set { _UniformSet2 = value; }
    }

    private string _Unifomrsize2;
    public string Unifomrsize2
    {
        get { return _Unifomrsize2; }
        set { _Unifomrsize2 = value; }
    }

    private decimal _UniformFee2;
    public decimal UniformFee2
    {
        get { return _UniformFee2; }
        set { _UniformFee2 = value; }
    }

    private string _PRAMaxMarks;
    public string PRAMaxMarks
    {
        get { return _PRAMaxMarks; }
        set { _PRAMaxMarks = value; }
    }

    private string _PRAMinMarks;
    public string PRAMinMarks
    {
        get { return _PRAMinMarks; }
        set { _PRAMinMarks = value; }
    }

    private string _PRA;
    public string PRA
    {
        get { return _PRA; }
        set { _PRA = value; }
    }
    private string _PRA1;
    public string PRA1
    {
        get { return _PRA1; }
        set { _PRA1 = value; }
    }
    private string _vendor;
    public string vendor
    {
        get { return _vendor; }
        set { _vendor = value; }
    }

    private string _cheque;
    public string cheque
    {
        get { return _cheque; }
        set { _cheque = value; }
    }

    private Int32 _BoyCategory1;
    public Int32 BoyCategory1
    {
        get { return _BoyCategory1; }
        set { _BoyCategory1 = value; }
    }

    private Int32 _GirlCategory1;
    public Int32 GirlCategory1
    {
        get { return _GirlCategory1; }
        set { _GirlCategory1 = value; }
    }

    private Int32 _BoyCategory2;
    public Int32 BoyCategory2
    {
        get { return _BoyCategory2; }
        set { _BoyCategory2 = value; }
    }

    private Int32 _GirlCategory2;
    public Int32 GirlCategory2
    {
        get { return _GirlCategory2; }
        set { _GirlCategory2 = value; }
    }

    private string _Paper1;
    public string Paper1
    {
        get { return _Paper1; }
        set { _Paper1 = value; }
    }

    private string _Paper2;
    public string Paper2
    {
        get { return _Paper2; }
        set { _Paper2 = value; }
    }

    private string _Paper3;
    public string Paper3
    {
        get { return _Paper3; }
        set { _Paper3 = value; }
    }

    private string _Paper4;
    public string Paper4
    {
        get { return _Paper4; }
        set { _Paper4 = value; }
    }

    private string _Paper5;
    public string Paper5
    {
        get { return _Paper5; }
        set { _Paper5 = value; }
    }

    private string _Paper6;
    public string Paper6
    {
        get { return _Paper6; }
        set { _Paper6 = value; }
    }

    private Int32 _Paper1P;
    public Int32 Paper1P
    {
        get { return _Paper1P; }
        set { _Paper1P = value; }
    }

    private Int32 _Paper2P;
    public Int32 Paper2P
    {
        get { return _Paper2P; }
        set { _Paper2P = value; }
    }

    private Int32 _Paper3P;
    public Int32 Paper3P
    {
        get { return _Paper3P; }
        set { _Paper3P = value; }
    }

    private Int32 _Paper4P;
    public Int32 Paper4P
    {
        get { return _Paper4P; }
        set { _Paper4P = value; }
    }

    private Int32 _Paper5P;
    public Int32 Paper5P
    {
        get { return _Paper5P; }
        set { _Paper5P = value; }
    }

    private Int32 _Paper6P;
    public Int32 Paper6P
    {
        get { return _Paper6P; }
        set { _Paper6P = value; }
    }

    private Int32 _Paper1F;
    public Int32 Paper1F
    {
        get { return _Paper1F; }
        set { _Paper1F = value; }
    }

    private Int32 _Paper2F;
    public Int32 Paper2F
    {
        get { return _Paper2F; }
        set { _Paper2F = value; }
    }

    private Int32 _Paper3F;
    public Int32 Paper3F
    {
        get { return _Paper3F; }
        set { _Paper3F = value; }
    }

    private Int32 _Paper4F;
    public Int32 Paper4F
    {
        get { return _Paper4F; }
        set { _Paper4F = value; }
    }

    private Int32 _Paper5F;
    public Int32 Paper5F
    {
        get { return _Paper5F; }
        set { _Paper5F = value; }
    }

    private Int32 _Paper6F;
    public Int32 Paper6F
    {
        get { return _Paper6F; }
        set { _Paper6F = value; }
    }

    private Int32 _Paper1A;
    public Int32 Paper1A
    {
        get { return _Paper1A; }
        set { _Paper1A = value; }
    }

    private Int32 _Paper2A;
    public Int32 Paper2A
    {
        get { return _Paper2A; }
        set { _Paper2A = value; }
    }

    private Int32 _Paper3A;
    public Int32 Paper3A
    {
        get { return _Paper3A; }
        set { _Paper3A = value; }
    }

    private Int32 _Paper4A;
    public Int32 Paper4A
    {
        get { return _Paper4A; }
        set { _Paper4A = value; }
    }

    private Int32 _Paper5A;
    public Int32 Paper5A
    {
        get { return _Paper5A; }
        set { _Paper5A = value; }
    }

    private Int32 _Paper6A;
    public Int32 Paper6A
    {
        get { return _Paper6A; }
        set { _Paper6A = value; }
    }

    private Int32 _Paper1T;
    public Int32 Paper1T
    {
        get { return _Paper1T; }
        set { _Paper1T = value; }
    }

    private Int32 _Paper2T;
    public Int32 Paper2T
    {
        get { return _Paper2T; }
        set { _Paper2T = value; }
    }

    private Int32 _Paper3T;
    public Int32 Paper3T
    {
        get { return _Paper3T; }
        set { _Paper3T = value; }
    }

    private Int32 _Paper4T;
    public Int32 Paper4T
    {
        get { return _Paper4T; }
        set { _Paper4T = value; }
    }

    private Int32 _Paper5T;
    public Int32 Paper5T
    {
        get { return _Paper5T; }
        set { _Paper5T = value; }
    }

    private Int32 _Paper6T;
    public Int32 Paper6T
    {
        get { return _Paper6T; }
        set { _Paper6T = value; }
    }

    private Int32 _Total1;
    public Int32 Total1
    {
        get { return _Total1; }
        set { _Total1 = value; }
    }

    private Int32 _Total2;
    public Int32 Total2
    {
        get { return _Total2; }
        set { _Total2 = value; }
    }

    private string _ImagepathF;
    public string ImagepathF
    {
        get { return _ImagepathF; }
        set { _ImagepathF = value; }
    }

    private string _ImagepathM;
    public string ImagepathM
    {
        get { return _ImagepathM; }
        set { _ImagepathM = value; }
    }

    private decimal _GrandUniforms;
    public decimal GrandUniforms
    {
        get { return _GrandUniforms; }
        set { _GrandUniforms = value; }
    }

    private string _status1;
    public string status1
    {
        get { return _status1; }
        set { _status1 = value; }
    }

    private string _SelfMail;

    public string SelfMail
    {
        get { return _SelfMail; }
        set { _SelfMail = value; }
    }
    private string _Uid;

    public string Uid
    {
        get { return _Uid; }
        set { _Uid = value; }
    }

    public int _Enqid;
    public int Enqid
    {
        get { return _Enqid; }
        set { _Enqid = value; }
    }
    public string _EnqDate;
    public string EnqDate
    {
        get { return _EnqDate; }
        set { _EnqDate = value; }
    }

    public string _EnyStuName;
    public string EnyStuName
    {
        get { return _EnyStuName; }
        set { _EnyStuName = value; }
    }
    public string _Stdand;
    public string Stdand
    {
        get { return _Stdand; }
        set { _Stdand = value; }
    }


    private string _Currency;

    public string Currency
    {
        get { return _Currency; }
        set { _Currency = value; }
    }
    
    public string _StuDob;
    public string StuDob
    {
        get { return _StuDob; }
        set { _StuDob = value; }
    }

    public string _StuSchool;
    public string StuSchool
    {
        get { return _StuSchool; }
        set { _StuSchool = value; }
    }

    public int _StuAge;
    public int StuAge
    {
        get { return _StuAge; }
        set { _StuAge = value; }
    }

    public string _ParentName;
    public string ParentName
    {
        get { return _ParentName; }
        set { _ParentName = value; }
    }

    public string _StuAddress;
    public string StuAddress
    {
        get { return _StuAddress; }
        set { _StuAddress = value; }
    }

    public string _StuComment;
    public string StuComment
    {
        get { return _StuComment; }
        set { _StuComment = value; }
    }

    public string _Confirm;
    public string Confirm
    {
        get { return _Confirm; }
        set { _Confirm = value; }
    }

    public decimal _StuGender;
    public decimal StuGender
    {
        get { return _StuGender; }
        set { _StuGender = value; }
    }

    public int _StuAddmissionConfirm;
    public int StuAddmissionConfirm
    {
        get { return _StuAddmissionConfirm; }
        set { _StuAddmissionConfirm = value; }
    }

    public string RMNo { get; set; }

    public string FeeType1 { get; set; }

    public string Note { get; set; }

    public string admissionstd { get; set; }

    public string TP { get; set; }



    public decimal latefee1 { get; set; }

    public decimal lateFee { get; set; }

    public decimal alltotal { get; set; }

    public string States { get; set; }
    public string Sector_Details { get; set; }
    public decimal CautionMoney { get; set; }
}
