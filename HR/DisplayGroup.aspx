<%@ Page  Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    AutoEventWireup="true" CodeFile="DisplayGroup.aspx.cs" Inherits="Groupanduser_DisplayGroup" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language="javascript" type="text/javascript">
    $(document).ready(function(){
//        onclickMenu(60);
    });
          function GetGroupDetails(){
            $.ajax({
                type:"POST",
                url:"DisplayGroup.aspx/GetgroupDetails",
                data:"{}",
                contentType:"application/json; charset=utf-8",
                dataType:"json",
                success:function(msg){
                    if(msg.d[0].Rownum > 0)
                    {
                        CreateTable(msg.d[0].Rownum,msg.d[0].Colnum,document.getElementById('<%=dvRecords.ClientID%>'),msg);
                    }
                    else
                    {
                        jAlert('Record not found.', 'Information Message', function(r) 
                        {
                            
                        });
                    }
                },
                error:function(){
                    document.getElementById('<%=dvRecords.ClientID%>').innerText="";
                }
            });
          }
     function CreateTable(rowCount, colCount, srcHolder,msg) 
     {
        srcHolder.innerText="";srcHolder.textContent="";
        mytable     = document.createElement("table");
        $(mytable).addClass('data-table');
        $(mytable).attr("align", "center");
        $(mytable).attr("style", "width: 50%;");
        mytablebody = document.createElement("tbody");
        var mybody =  srcHolder.appendChild(mytable);  
        colCount = colCount + 2;
        rowCount =rowCount + 1;
        for(var j = 0; j < rowCount; j++) {
        // creates a <tr> element
            mycurrent_row = document.createElement("tr");
            if(j==0){
                $(mycurrent_row).attr("align", "center");
                $(mycurrent_row).attr("style", "color:blue; font-weight:bold;");
                $(mycurrent_row).addClass('HeaderRow');
            }
            else{
               // $(mycurrent_row).addClass('RowStyle');
                   if(j%2===0)
                        $(mycurrent_row).addClass('even');
                    else
                        $(mycurrent_row).addClass('odd');
            }
            
            for(var i = 1; i < 3; i++) {
            // creates a <td> element
                mycurrent_cell = document.createElement("td");
               // $(mycurrent_cell).addClass('tdField')


                if (j == 0) {
                    mycurrent_cell.setAttribute("align", "center");
                    if (i == 1) {
                        mycurrent_cell.innerText = msg.d[0].ColGroupName;
                        mycurrent_cell.textContent = msg.d[0].ColGroupName;
                    }
                    if (i == 2) {
                        mycurrent_cell.innerText = msg.d[0].Saturday;
                        mycurrent_cell.textContent = msg.d[0].Saturday;

                    }
//                    if (i == 3) {
//                        mycurrent_cell.innerText = msg.d[0].Name;
//                        mycurrent_cell.textContent = msg.d[0].Name;

//                    }
//                    if (i == 4) {
//                        mycurrent_cell.innerText = msg.d[0].Name1;
//                        mycurrent_cell.textContent = msg.d[0].Name1;

//                    }
//                    if (i == 5) {
//                        mycurrent_cell.innerText = msg.d[0].NativeAddress;
//                        mycurrent_cell.textContent = msg.d[0].NativeAddress;

//                    }
                }
                else{	
                    if((i+1)%2==0)
                        
                    $(mycurrent_cell).attr("align","left");
                    if(i==1){
                        mycurrent_cell.innerText =  msg.d[j-1].GroupName;
                        mycurrent_cell.textContent =  msg.d[j-1].GroupName;
                        $(mycurrent_cell).attr("style","width: 30%;");
                    }
//                    else if(i==2){
//                        mycurrent_cell.innerText =  msg.d[j-1].GroupDescription;
//                         mycurrent_cell.textContent =  msg.d[j-1].GroupDescription;
//                        $(mycurrent_cell).attr("style","width: 30%;"); 
//                    }
//                    else if(i==3){
//                        $(mycurrent_cell).attr("style", "width:6%;");
//                        $(mycurrent_cell)[0].innerHTML = "<a href='#' class='table-edit'></a>";
////                        $(mycurrent_cell)[0].innerHTML = "<a href='#' class='table-edit' onclick='Redirectpage("+msg.d[j-1].GroupId+","+i+");'></a>";
//                        if( msg.d[j-1].GroupName=="admin"){
//                            $(mycurrent_cell).attr("disabled","disabled");
//                        }
//                    }
//                    else if(i==4){
//                        $(mycurrent_cell).attr("style","width: 10%;"); 
//                         var username = '<%= Session["UserName"] %>'
//                       if(username.toLowerCase()=="admin")
//                           $(mycurrent_cell)[0].innerHTML = "<a href='#'  class='table-delete'></a>";
//                       // $(mycurrent_cell)[0].innerHTML = "<a href='#' onclick='PromptAlert("+msg.d[j-1].GroupId+");' class='table-delete'></a>";
//                       else
//                        $(mycurrent_cell)[0].innerHTML = "<a href='#' class='table-delete'></a>";
//                        

//                        if( msg.d[j-1].GroupName=="admin"){
//                            $(mycurrent_cell).attr("disabled","disabled");
//                        }
//                    }
                    else if(i==2){
                        $(mycurrent_cell).attr("style","width: 10%;");
                        $(mycurrent_cell)[0].innerHTML = "<a href='#' onclick='Redirectpage(" + msg.d[j - 1].GroupId + "," + i + ");' style='color:Navy;'>Show Users</a><a href='#' class='table-edit'></a>";
                    }
                }
                mycurrent_row.appendChild(mycurrent_cell);
                }
                mytablebody.appendChild(mycurrent_row);
            }
            mytable.appendChild(mytablebody);
            mybody.appendChild(mytable);
            $(mytable).attr({ID:"tbl1",border:"1",width:"50%",cellpadding:"0",cellspacing:"0"});
        }
		function IsValidNumber(ipNum)
		{
			if(isNaN(ipNum))
			{
				alert("Invalid Number!");
				return false;
			}
			else if(ipNum < 1)
			{
				alert("Number should be greater than 0!");
				return false;
			}
			else
			{
			return true;
			}
		}

    function Redirectpage(strGroupId,strnum)
    {
        if(strnum==3)
        {
            window.location="CreateGroup.aspx?GroupID=" +strGroupId;
        }
        else
        {
            window.location="DisplayUser.aspx?GroupID=" +strGroupId;
        }
    }
    function fnRedirectpage()
    {
        window.location="CreateGroup.aspx";
    }
    function PromptAlert(strGroupId)
    {
        jConfirm('Are you sure, you want to delete this group. It will delete all users under this group.', 'Prompt for deletion', function(r)
        {
            if(r)
            {
                fndeletegroup(strGroupId);
            }
        });  
    }
    function fndeletegroup(strGroupId)
    {
        $.ajax
        ({
            type:"POST",
            url:"DisplayGroup.aspx/Deletegroup",
            data:"{strGroupId:'"+strGroupId+"'}",
            contentType:"application/json; charset=utf-8",
            dataType:"json",
            success:function(msg)
            {
                switch(msg.d[0].UserCount)
                {
                    case 100:
                        jAlert('Group deleted successfully','Record Deleted', function(r)
                        {
                            GetGroupDetails();
                        });                             
                        return;
                    break;
                    case 0:
                    case -1:
                        jAlert('Group not deleted.', 'Record not Deleted', function(r) {});
                        return; 
                    break;
                }
            },
            error: function()
            {
                 jAlert('Error occured while deleting record.', 'Error occured', function(r) {});
                 return; 
            }
        });
      }    
    </script>

    <script type="text/javascript" language="javascript">
    var NotpgPrefix = "pg";
    var NotcurrPage = 1;
    var NotrecCount = 0;
    var NotpgSize = 9;       
    var NotpgCount = 1;
    function manageNotificationPageNumbers() {
        var obj = document.getElementById("NotificationpageNumbers");            
        obj.innerHTML = "";            
        for (i = 1; i <= NotpgCount; i++)
        {
            obj.innerHTML += "<a href='javascript:void(0);' onclick='showNotificationPage(" + i + ")'>" + i + "</a> ";
        }
    }

    function manageNotificationPaging() {
        $('#NotificationpageNumbers').hide();
        var obj = document.getElementById('<%=dvRecords.ClientID%>');//document.getElementById("dvRecords");
        var divs = obj.getElementsByTagName("tr");
        if(divs !=null){
            for (i = 1; i <= divs.length - 1 ; i++)
            {
                if (NotrecCount > NotpgSize) 
                {
                    NotpgCount ++;
                    NotrecCount = 0;
                }
                 var NotpgName = NotpgPrefix + NotpgCount; // Create div name as per current page
                 {
                       divs[i].setAttribute("name", NotpgName);
                 }
               NotrecCount++;
            }
            if (NotpgCount > 1) 
            {
                manageNotificationPageNumbers();
                showNotificationPage(NotcurrPage);
            }
            else {
                var obj1 = document.getElementById('<%=PagingNot.ClientID%>');//document.getElementById("PagingNot");
                obj1.style.visibility = "hidden";
            }
        }
    }
    function showNotificationPage(NotpageNum) {
        $('#NotificationpageNumbers').show();
        var NotpgName = NotpgPrefix + NotpageNum;
        var obj = document.getElementById('<%=dvRecords.ClientID%>');//document.getElementById("dvRecords");

        var divs = obj.getElementsByTagName("tr");
        NotcurrPage = NotpageNum;
        for (i = 1; i <= divs.length - 1; i++)
        {
            if (divs[i].getAttribute("name") == NotpgName){
                divs[i].style.display = "table-row";
            }
            else {
                divs[i].style.display = "none";
            }
        }
    }

    function movePrevious() 
    {
        if ((NotcurrPage - 1) < 1) 
        {
            NotcurrPage = NotpgCount;
        }
        else 
        {
            NotcurrPage--;
        }
        //document.getElementById("textname").value = NotcurrPage;
        showNotificationPage(NotcurrPage);

    }

    function moveNext()
    {
        if ((NotcurrPage + 1) > NotpgCount) {
            NotcurrPage = 1;
        }
        else {
            NotcurrPage++;
        }
           showNotificationPage(NotcurrPage);
    }

    </script>

   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        
   HR >>Assign As User</span>--%>
    <div class="header" style="background-color:#060613;color:FloralWhite; display:none;">
    </div>
    <div class="form">
        <div id="dvRecords" runat="server" align="center" style="width: 100%; padding-left:0px;">
        <center></center>
        </div>
        <div id="PagingNot" runat="server" style="display: none;">
            <a href="javascript:void(0);" onclick="movePrevious()">Previous</a> <a href="javascript:void(0);"
                onclick="moveNext()">Next</a></div>
        <div id="NotificationpageNumbers" style="margin: 0px; width: 100%; display: none;">
        </div>
        <table cellpadding="0" cellspacing="0" width="100%">
            <tr>
                <td>
                    <asp:Label ID="lblMessage" runat="server" Font-Bold="True" ForeColor="#FF3300"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="height: 15px;">
                </td>
            </tr>
            <tr style="display:none;">
                <td align="center">
                    <input type="button" onclick="fnRedirectpage();" runat="server" id="btnCreateGroup"
                        value="ADD GROUP" class="button" style="width: 15%;"  disabled />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
