<%@ Page  Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    AutoEventWireup="true" CodeFile="DisplayUser.aspx.cs" Inherits="Groupanduser_DisplayUser"
    EnableEventValidation="false" %>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language="javascript" type="text/javascript">
    $(document).ready(function(){
//    onclickMenu(60);
    });
      function Getuserdetails(strGroupID)
      {
          $.ajax
          ({
                type:"POST",
                url:"DisplayUser.aspx/Getuserdetails",
                data:"{strGroupId:'"+strGroupID+"'}",
                contentType:"application/json; charset=utf-8",
                dataType:"json",
                success:function(msg)
                {
                    OnSuccess(msg.d);
                },
                error: function()
                {
                     jAlert('Error occured while deleting record.', 'Error occured', function(r) {}); 
                }
          });
      }
      function OnSuccess(response)
      {
          if(response[0].UserId != 0)
          {
            start(response[0].Rownum, response[0].Colnum, document.getElementById('<%=dvRecords.ClientID%>'),response);
            manageNotificationPaging();
          }
          else
          {
            fnCreateuser(response[0].GroupId)
          }  
      }
    </script>

    <script type="text/javascript">

    function start(rowCount, colCount, srcHolder,response) 
    {
        srcHolder.innerText="";srcHolder.textContent="";
        mytable= document.createElement("table");
        $(mytable).addClass('data-table');
        mytablebody = document.createElement("tbody");
        var mybody =  srcHolder.appendChild(mytable);
        rowCount = rowCount+1;//colCount=colCount+1;
        for(var j = 0; j < rowCount; j++) 
        {
            mycurrent_row = document.createElement("tr");
            if(j==0)
            {
                $(mycurrent_row).attr("align","center");
                $(mycurrent_row).addClass('HeaderRow');
            }
            else
            {
                   if(j%2===0)
                        $(mycurrent_row).addClass('even');
                    else
                        $(mycurrent_row).addClass('odd');
            }
                     
            for(var i = 1; i < 10; i++) 
            {
                mycurrent_cell = document.createElement("td");          
                if(j==0)
                {
                }
	                    if(j==0)
	                    {
                             $(mycurrent_cell).attr("align","center");
			        		 if(i==1){
			        		     mycurrent_cell.innerText = response[0].ColFirstName;
			        		     mycurrent_cell.textContent = response[0].ColFirstName;
			        		 }
			        		 if(i==2){
			        		    mycurrent_cell.innerText = response[0].ColLastName;
			        		    mycurrent_cell.textContent = response[0].ColLastName;
			        		}
			        		if (i == 3) {
			        		    mycurrent_cell.innerText = response[0].ColAddress;
			        		    mycurrent_cell.textContent = response[0].ColAddress;
			        		}

			        		if (i == 4) {
			        		    mycurrent_cell.innerText = response[0].ColContactNo;
			        		    mycurrent_cell.textContent = response[0].ColContactNo;
			        		}
			        		if (i == 5) {
			        		    mycurrent_cell.innerText = response[0].ColEmail;
			        		    mycurrent_cell.textContent = response[0].ColEmail;
			        		}
			        		if (i == 6) {
			        		    mycurrent_cell.innerText = response[0].ColUserName;
			        		    mycurrent_cell.textContent = response[0].ColUserName;
			        		}
			        		if (i ==7) {
			        		    mycurrent_cell.innerText = response[0].ColHighestQualification;
			        		    mycurrent_cell.textContent = response[0].ColHighestQualification;
			        		}
			        		 
			        		if (i == 8) {
			        		    mycurrent_cell.innerText = response[0].Name1;
			        		    mycurrent_cell.textContent = response[0].Name1;
			        		}
			        		if (i == 9) {
			        		    mycurrent_cell.innerText = response[0].MotherTongue;
			        		    mycurrent_cell.textContent = response[0].MotherTongue;
			        		}
    					}
    					else{	
			                 //mycurrent_cell.setAttribute("align","left");
			                 $(mycurrent_cell).attr("align","left");
			        		 if(i==1){
			        		     mycurrent_cell.innerText = response[j - 1].Name;
			        		     mycurrent_cell.textContent = response[j - 1].Name;
								 $(mycurrent_cell).attr("style","width: 10%;"); 
			        		 }
			        		 else if(i==2){
			        		     mycurrent_cell.innerText = response[j - 1].Destination;
			        		     mycurrent_cell.textContent = response[j - 1].Destination;
			        		    $(mycurrent_cell).attr("style","width: 10%;"); 
			        		 }
			        		 else if(i==3){
			        		     mycurrent_cell.innerText = response[j - 1].Address;
			        		     mycurrent_cell.textContent = response[j - 1].Address;
			        		    $(mycurrent_cell).attr("style","width: 10%;"); 
			        		 }
			        		 else if(i==4){
			        		     mycurrent_cell.innerText = response[j - 1].ContactNo;
			        		     mycurrent_cell.textContent = response[j - 1].ContactNo;
			        		    $(mycurrent_cell).attr("style","width: 10%;");  
			        		 }
			        		 else if(i==5){
			        		     mycurrent_cell.innerText = response[j - 1].Email;
			        		     mycurrent_cell.textContent = response[j - 1].Email;
			        		    $(mycurrent_cell).attr("style","width: 10%;"); ; 
			        		 }
			        		 else if(i==6){
			        		     mycurrent_cell.innerText = response[j - 1].UserName;
			        		     mycurrent_cell.textContent = response[j - 1].UserName;
			        		    $(mycurrent_cell).attr("style","width: 10%;");  
			        		 }
			        		 else if(i==7){
			        		     mycurrent_cell.innerText = response[j - 1].Password;
			        		     mycurrent_cell.textContent = response[j - 1].Password;
			        		    $(mycurrent_cell).attr("style","width: 10%;");  
			        		 }
			        		 else if(i==8){
			        		     $(mycurrent_cell).attr("style","width: 5%;");  
   	                             $(mycurrent_cell)[0].innerHTML = "<a href='#' onclick='fnEdituser("+response[j-1].UserId+","+response[j-1].GroupId+")' class='table-edit'></a>";
			        		 }
			        		 else if(i==9)
			        		 {
			        		     $(mycurrent_cell).attr("style","width: 5%;"); 
			        		    var username = '<%= Session["UserName"] %>'
                                if(username.toLowerCase()=="admin")
   	                                 $(mycurrent_cell)[0].innerHTML = "<a href='#' onclick='PromptAlert("+response[j-1].UserId+","+response[j-1].GroupId+")' class='table-delete'>Delete</a>";
   	                            else    
   	                                  $(mycurrent_cell)[0].innerHTML = "<a href='#' class='table-delete'></a>";
   	                             
	                             if(response[j-1].GroupName=="admin"){
	                                $(mycurrent_cell).attr("disabled","disabled");
	                             }
			        		 }
						}
                mycurrent_row.appendChild(mycurrent_cell);
            }
            // appends the row <tr> into <tbody>
            mytablebody.appendChild(mycurrent_row);
        }
        // appends <tbody> into <table>
        mytable.appendChild(mytablebody);
        // appends <table> into <body>
        mybody.appendChild(mytable);
        // sets the border attribute of mytable to 2;
      $(mytable).attr({ID:"tbl1",border:"1",width:"95%",cellpadding:"0",cellspacing:"0"});
    }
    function Redirectpage(strGroupId){
       window.location="DisplayGroup.aspx?GroupID=" +strGroupId;
    }
    function fnEdituser(strUserId,strGroupId){
       window.location="CreateUser.aspx?UserID="+strUserId+"&GroupID=" +strGroupId;
    }
    function fnCreateuser(){
       window.location="CreateUser.aspx?GroupID=" +document.getElementById("<%=HiddenGroupID.ClientID%>").value ;
    }
    function PromptAlert(strUserId,strGroupId){
        jConfirm('Are you sure, you want to delete this user', 'Prompt for deletion', function(r){
            if(r){
                fndeleteuser(strUserId,strGroupId);
            }
        });  
    }
       function fndeleteuser(strUserId,strGroupId)
       {
        $.ajax
        ({
                type:"POST",
                url:"DisplayUser.aspx/Deleteuser",
                data:"{strGroupId:'"+strGroupId+"',strUserId:'"+strUserId+"'}",
                contentType:"application/json; charset=utf-8",
                dataType:"json",
                success:function(msg){
                    switch(msg.d[0].UserCount)
                    {
                        case 100:
                            jAlert('User deleted successfully', 'Record Deleted', function(r) {
                                Getuserdetails(strGroupId);
                            }); 
                        break;
                        case 0:
                        case -1:
                            jAlert('User not deleted.', 'Record not Deleted', function(r) {}); 
                        break;
                    }
                },
                error: function(){
                     jAlert('Error occured while deleting record.', 'Error occured', function(r) {}); 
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

    function manageNotificationPaging()
    {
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
    function showNotificationPage(NotpageNum)
    {
        var NotpgName = NotpgPrefix + NotpageNum;
        var obj = document.getElementById('<%=dvRecords.ClientID%>');

        var divs = obj.getElementsByTagName("tr");
        NotcurrPage = NotpageNum;
        for (i = 1; i <= divs.length - 1; i++)
        {
            if (divs[i].getAttribute("name") == NotpgName)
            {
                divs[i].style.display = "table-row";
            }
            else 
            {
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

  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        
         Administrator >> User Management >> Show Users</span>--%>
    <div class="header" style="background-color:#20b2aa;color:FloralWhite;">
    </div>
    <div class="form">
        <input id="HiddenGroupID" runat="server" type="hidden" enableviewstate="true" />
        <div id="dvRecords" runat="server" style="width: 100%;">
        </div>
        <div id="PagingNot" runat="server" style="display: none;">
            <a href="javascript:void(0);" onclick="movePrevious()">Previous</a> <a href="javascript:void(0);"
                onclick="moveNext()">Next</a></div>
        <div id="NotificationpageNumbers" style="margin:0px; width: 100%; display: none;">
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
            <tr>
                <td align="center">
                    <input type="button" onclick="fnCreateuser();" value="ADD USER" class="button" style="width: 120px;" />
                    <input type="button" onclick="Redirectpage();" value="BACK" class="button" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
