<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Support.aspx.cs" 
Inherits="Document_Support"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<!DOCTYPE html>
<html lang="en">
<body>
<head>
    <meta charset="utf-8">
    <title></title>   

    <!-- Favicon -->
   

   <%-- <!-- Google Web Fonts -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Barlow:wght@500;600;700&family=Open+Sans:wght@400;600&display=swap" rel="stylesheet">--%> 

<%--    <!-- Icon Font Stylesheet -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.10.0/css/all.min.css" rel="stylesheet">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.4.1/font/bootstrap-icons.css" rel="stylesheet">

    <!-- Libraries Stylesheet -->
    <link href="lib/owlcarousel/assets/owl.carousel.min.css" rel="stylesheet">--%>


    <style>
        root
        {
            padding:0px;
            
        }
    </style>
    <script type="text/javascript" language="javascript">
        var moti = '<%=Session["UserName"]%>';
    </script>
</head>



 <h1 style="
    text-align: center;
    border: 1px solid black;    
    background-color: #e4edfc;
    margin:0px;
    height: 50px;">Contact For Any Queries</h1>

<div>
      <div class="col-lg-6" style="min-height: 450px;">
          <div class="position-relative h-100">
                      <img src="../css/images/IMG.PNG.jpg" style="width: 584px; height: 390px; object-fit:cover;padding-top:50px;  padding:0px;"  alt=""/>
                        
          </div>
      </div>
</div>
<div>
            <div class="col-lg-3 col-md-6" style="top: 50px;">
                <h3 style="border: 2px solid DodgerBlue;"><b>Support Team</b></h3>
                <div class="d-flex flex-column justify-content-start">
                <p class="mb-0"><i class="bi bi-telephone-fill"></i><b>Mobile1 :&nbsp;&nbsp;<%=Session["supportno1"]%></b></p>
               <p class="mb-0"><i class="bi bi-telephone-fill"></i><b>Mobile2 :&nbsp;&nbsp;<%=Session["supportno2"]%></b></p>
              <p class="mb-2"><i class="bi bi-mailbox2"></i><b>Email :&nbsp;&nbsp;<%=Session["supportemailid"]%></b></p> 
              <p>
               <a class="text-secondary" href="https://api.whatsapp.com/send?phone=(<%=Session["supportno1"]%>)&text=<%=Session["Sname"]%>&source=&data=&app_absent" target="_blank">            
                <svg xmlns="http://www.w3.org/2000/svg" width="35" height="35" fill="#25D366" class="bi bi-whatsapp" viewBox="0 0 16 16"   style=" margin-bottom: -8px;"> 
                <path d="M13.601 2.326A7.854 7.854 0 0 0 7.994 0C3.627 0 .068 3.558.064 7.926c0 1.399.366 2.76 1.057 3.965L0 16l4.204-1.102a7.933 7.933 0 0 0 3.79.965h.004c4.368 0 7.926-3.558 7.93-7.93A7.898 7.898 0 0 0 13.6 2.326zM7.994 14.521a6.573 6.573 0 0 1-3.356-.92l-.24-.144-2.494.654.666-2.433-.156-.251a6.56 6.56 0 0 1-1.007-3.505c0-3.626 2.957-6.584 6.591-6.584a6.56 6.56 0 0 1 4.66 1.931 6.557 6.557 0 0 1 1.928 4.66c-.004 3.639-2.961 6.592-6.592 6.592zm3.615-4.934c-.197-.099-1.17-.578-1.353-.646-.182-.065-.315-.099-.445.099-.133.197-.513.646-.627.775-.114.133-.232.148-.43.05-.197-.1-.836-.308-1.592-.985-.59-.525-.985-1.175-1.103-1.372-.114-.198-.011-.304.088-.403.087-.088.197-.232.296-.346.1-.114.133-.198.198-.33.065-.134.034-.248-.015-.347-.05-.099-.445-1.076-.612-1.47-.16-.389-.323-.335-.445-.34-.114-.007-.247-.007-.38-.007a.729.729 0 0 0-.529.247c-.182.198-.691.677-.691 1.654 0 .977.71 1.916.81 2.049.098.133 1.394 2.132 3.383 2.992.47.205.84.326 1.129.418.475.152.904.129 1.246.08.38-.058 1.171-.48 1.338-.943.164-.464.164-.86.114-.943-.049-.084-.182-.133-.38-.232z"/>
                 </svg> <span style="font-size: 25px;" ><b> Contact WhatsApp</b></span>
                    </a>             
                 </p>                                                                            
                 </div>                                             
            </div>
            <div class="col-lg-3 col-md-6" style="top: 50px;">
                <h3 style="border: 2px solid DodgerBlue;"> <b>Account Manager</b></h3>
                <p class="mb-0"><i class="bi bi-person-lines-fill"></i><b>Name : <%=Session["accountmgrname"]%></b></p>
                 <p class="mb-0"><i class="bi bi-telephone-fill"></i> <b>Mobile : <%=Session["accountmgrmob"]%></b></p>
                <p class="mb-2"><i class="bi bi-mailbox2"></i> <b>Email : <%=Session["accountmgremailid"]%> </b></p>
            </div>
             <div class="col-lg-3 col-md-6" style="top: 50px;">
                <h3 style="border: 2px solid DodgerBlue;"><b> Complaint Details </b></h3>
                <%--<p class="mb-0"><i class="bi bi-person-lines-fill"></i><b>Name : Mr.Puranchandra Muni</b></p> --%>               
                <p class="mb-0"><i class="bi bi-telephone-fill"></i> <b>Mobile : <%=Session["complaintmob"]%> </b></p>
                <p class="mb-2"><i class="bi bi-mailbox2"></i> <b>Email : <%=Session["complaintemailiD"]%> </b></p>
            </div>
      
        <br />
        <br />

</div>

    <h1 style="border: 1px solid black; background-color: #4eb73324 ;  padding:0px;  margin-top: 350px; height: 50px;"><a href="https://edusofterp.in/"><b>If Any Queries  Visit to Website........</a></b></h1>   
  
</body>
</html>
</asp:Content>

