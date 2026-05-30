<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ProfessorMaster.aspx.cs" Inherits="HR_ProfessorMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
        <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />

    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />

    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
         .even{background-color:#E5E4E2}
    </style>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            fnImagesave();
            //            var elementName = $('.pageHead').val();
            //            $('#pageHead').text(elementName).attr("href", "../MENUS/MasterMenu.aspx");
            //            $('#subHead').text('Professor Master');
            //<input type="hidden" value="Masters" class="pageHead" /> 

            $('#txtdate')[0].value = fngetDate();
            $("#tableAdd").show();
            $('#tblsearch').hide();
            $('#tblautocomplete').hide();
            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            $("#txtDateofBirth").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            $("#txtJoiningDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });


            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {

                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
            $('#txtName').bind('keyup', function (e) {
                debugger;
                fnPostdetails($('#txtName'));
            });

            $("#btnSubmit").click(function () {
                debugger;
                if ($("#ddlPost").val() == "0") {
                    jAlert('Please select Post', 'Error Message', function (r) {
                        $("#ddlPost").focus();
                    });
                    return;
                }
                else if ($("#txtName").val() == "") {
                    debugger;
                    jAlert('Enter  Name.', 'Error Message', function (r) {
                        $("#txtName").focus();
                    });
                    return;
                }

                else if ($("#txtspecificsubj").val() == "") {
                    jAlert('Enter Subject.', 'Error Message', function (r) {
                        $("#txtspecificsubj").focus();
                    });
                    return;
                }
                else if ($("#txtleclimit").val() == "") {
                    jAlert('Enter   Lecture Limit .', 'Error Message', function (r) {
                        $("#txtleclimit").focus();
                    });
                    return;

                }

                else {

                    $.ajax({
                    
                        type: "POST",
                        data: "{Professor_id: '" + $("#txtid").val() + "',Name: '" + $("#txtName").val() + "',  SpecificSubject: '" + $("#txtspecificsubj").val() + "', LectureLimit: '" + $("#txtleclimit").val() + "', val:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                        url: "ProfessorMaster.aspx/NewStaffEntry",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d == "-1") {
                                jAlert('Staff already exists', 'Error Message', function (r) {
                                    $('#ddlBank').focus();
                                });
                                return;
                            }
                            else {
                                jAlert('Staff Added', 'Information Message', function (r) {
                                    Clear();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            console.log(msg);
                        }


                    });
                }
            });


        });


        function OnRadioClick(control) {
            debugger;
            if (control.value == 2) {
                $('#tblautocomplete').show();
                $("#tableAdd").hide();
                $('#img1').show();
           
                fngetdata();

            }
            else {


                $('#img1')[0].src = "../Images/boy_100x100.jpg"
                $('#img1').hide();

                $('#HiddenPhoto')[0].value = "";
                $("#tableAdd").show();
                $('#tblautocomplete').hide();
          
            }

        }

//        function OnRadioClick(ratio) {

//            debugger;
////                if ($("#rbtAddition").is(":checked")) {
//                    $("#tableAdd").show();
//                 $('#img1').hide();
//                  $('#HiddenPhoto')[0].value = "";
//                    $('#tblautocomplete').hide();

//                    if (ratio.value == "2") {
//                        debugger;

//                        $('#tblautocomplete').show();
//                        $("#tableAdd").hide();

//                        //  $('#img1').hide();
//                        // });
//                        fngetdata();

//                    }
//                    else {
//                        $("#tableAdd").show();

//                    }
//            }

////        }
//       
        function OnblurPostCode(ld) {
            debugger;
                $('#txtName').blur(function () {
                    if ($('#txtName')[0].value == "") {
                        jAlert('please enter value', 'warning message', function (r) {
                            $('#txtName').focus();
                        });
                        return;
                    }
                    else {
                        if ($('input[name=name="Chknewupdate"]:checked').val() == 1) {
                            fnPostdetails();
                        }
                    }
                });
            }

            function fnImagesave() {
           debugger;
            var button = $('#img1'), interval;
            $.ajax_upload(button,
		{
		    action: 'FileHandler.ashx',
		    name: 'myfile',
		    onSubmit: function (file, ext) {
		    },
		    onComplete: function (file, response) {
		        button.removeClass('hover');
		        window.clearInterval(interval);
		        $('#img1').show();
		        $('#img1')[0].src = "../Images/Student/" + file;
		        $('#HiddenPhoto')[0].value = "../Images/Student/" + file;
		    }
		});
        }


        function fnPostdetails(control) {

            debugger;
            $.ajax({
                type: "POST",
                url: "ProfessorMaster.aspx/EditStaff",
                data: "{Name:'" + $(control)[0].value + "', Post:'" + $("#ddlPost option:selected").text() + "', State: '" + ($("#rbtAddition").is(":checked") == "1" ? "1" : $("#rbtUpdation").is(":checked") == "1" ? "2" : "0") + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {

                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtid')[0].value = LTrim(RTrim(loc_array[7]));
                            $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtAddress')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtContact')[0].value = LTrim(RTrim(loc_array[2]));
                            $('#txtEmail')[0].value = LTrim(RTrim(loc_array[3]));
                            $('#ddlGender')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#ddlMaritalStatus')[0].value = LTrim(RTrim(loc_array[5]));
                            $('#txtEducation')[0].value = LTrim(RTrim(loc_array[6]));
//                            $('#txtJoiningDate')[0].value = LTrim(RTrim(loc_array[7]));


                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        function GetPostList() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "ProfessorMaster.aspx/GetPostList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddlPost").empty();
//                    $("#ddlPost").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }
        GetPostList();

       
        function fnCalculateAge(control) {
            var date = control.value;

            var d1 = date.search("d");
            var m1 = date.search("m");
            var y1 = date.search("y");
            if (date == "" || d1 >= 0 || m1 >= 0 || y1 >= 0) {
                $("#txtage")[0].value = "";
            }
            else {

                var myarray = date.split('/');
                var y = myarray[2];
                var m = myarray[1];
                var d = myarray[0];

                var now = new Date();
                var nowYear = now.getFullYear();
                var age = nowYear - y;
                $("#txtage")[0].value = age;
            }

            DoBlur(control);
        }
        $('#txtprofessorname').bind('keyup', function (e) {
            fnPostdetails($('#txtprofessorname'));
        });
        function OnblurPostCode(ld) {
            $('#txtprofessorname').blur(function () {
                if ($('#txtprofessorname')[0].value == "") {
                    jAlert('please enter value', 'warning message', function (r) {
                        $('#txtprofessorname').focus();
                    });
                    return;
                }
                else {
                    if ($('input[name=name="Chknewupdate"]:checked').val() == 2) {
                        fnPostdetails1();
                    }
                }
            });
        }

       
        function fngetdata() {
            debugger;
            $.ajax({
                type: "POST",
                url: "ProfessorMaster.aspx/GetProfessors",
                data: "{Name: '" + $("#txtName").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#tblautocomplete').show();
                                $('#tableAdd').hide();
                                $('#tblautocomplete').show();
                                addTableRow('#tblautocomplete', msg);
                                $('#txName').focus();
                            }
                            else {
                                //jAlert('Record not found.', 'Information Message', function(r) {
                                //  $('#autocompleteTable').hide();
                                //   $('#table1').show();$('#table2').hide();
                                //  });
                            }
                        }
                    }
                },
                error: function (msg) {
                    $('#tblautocomplete').hide();
                    $('#tableAdd').show(); $('#tblautocomplete').hide();
                }
            });
        }                 
   
         function addTableRow(jQtable, msg) {
                    debugger;
                    var table = document.getElementById(jQtable.replace('#', ''));
                    jQtable = $(jQtable);

                    for (var z = 0; z < msg.d.length; z++) {
                        debugger;
                        var count = table.rows.length;
                        jQtable.each(function () {
                            var $table = $(this);
                            // Number of td's in the last table row         
                            var n = $('tr:last td', this).length + 1;
                            var tds;
                            if (((count) % 2) === 0)
                                tds = "<tr class='odd'>";
                            else
                                tds = "<tr class='even'>";

                            for (var i = 0; i < n; i++) {
                                debugger;
                                switch (i) {
                                    case 0:
                                        tds += "<td style='width:5%;'align='center'>"; 
                                        tds += count;
                                        tds += "</td>";
                                        break;
                                    case 1:
                                        tds += "<td style='width:5%;'align='left' >";
                                        tds += msg.d[z].ID;
                                        tds += "</td>";
                                        break;
                                    case 2:
                                        tds += "<td style='width:20%;'align='left' >";
                                        tds += msg.d[z].Name;
                                        tds += "</td>";
                                        break;
                                    case 3:
                                        tds += "<td style='width:5%;'align='center' >";
                                        tds += msg.d[z].ContactNo;
                                        tds += "</td>";
                                        break;
                                                            
                                    case 4:
                                        tds += "<td style='width:5%;' >";
                                        tds += "<a href='#' onclick='UpdateRecord(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                        tds += "</td>";
                                        break;



                                }
                            }
                            tds += '</tr>';

                            if ($('tbody', this).length > 0) {
                                $('tbody', this).append(tds);
                            }
                            else {
                                $(this).append(tds);
                            }
                        });
                    }
                }

            //add keydownenven to textbox
            $('#tblautocomplete input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
       
        function PromptAlert(id) {
            $.ajax
            ({
                type: "POST",
                url: "ProfessorMaster.aspx/DeleteProfessorDetails",
                data: "{PreofessorId:'" + id + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        if (msg.d == "100") {
                            jAlert('Data Deleted Sucessfully', 'Informaton Message', function (r) {
                                fnsearchprofessor()
                            });
                        }
                        else if (msg.d == "50") {
                            jAlert('Professor Already assigned in Time Table', 'Error Message', function (r) {
                                //fnsearchprofessor()
                            });
                        }
                        else {
                            jAlert('While Deleteting Professor Details', 'Error Message', function (r) {
                                //fnsearchprofessor()
                            });
                        }
                    }
                    else {
                        jAlert('Error While Deleteting Data', 'Error Message', function (r) {
                        });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtprofessorname').focus(); });
                }
            });
        }
        function UpdateRecord1(ID) {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "ProfessorMaster.aspx/GetExistingProfessorDetails",
                data: "{PreofessorId:'" + ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 && msg.d[0] != "" && msg.d[0] != "null" && msg.d[0] != null) {
                        AssignvalueTextBoxes(msg.d[0]);
                        $('#btnSubmit').attr('disabled', false);
                        $('#btnSubmit')[0].value = "UPDATE";
                    }
                    else {
                        jAlert('Error While Fetching Data', 'Error Message', function (r) {
                        });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtprofessorname').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
        debugger;
            $('#txtid')[0].value = item.ID;
         
            $('#txtName')[0].value = item.Name;
            $('#txtAddress')[0].value = item.Address;

            $('#txtContact')[0].value = item.ContactNo;
            $('#txtEmail')[0].value = item.Semester;
            $('#txtEducation')[0].value = item.status1;
            $('#txtspecificsubj')[0].value = item.PNRStatus;
            $('#txtleclimit')[0].value = item.result;
            $('#ddlPost').val(item.TW);
            $('#ddlGender').val(item.Date);
            $('#ddlMaritalStatus').val(item.Remarks);
            $('#img1').show();
            $('#img1')[0].src = item.Imagepath;
            $('#HiddenPhoto')[0].value = item.Imagepath;
        }


        function deleteRow(tableID) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];

                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            }
            catch (e) {
                alert(e);
            }
        }

        function UpdateRecord(ID) {

            $('#tblautocomplete').hide();
            $('#tableAdd').show();
            $('#txtid')[0].value = ID;
            UpdateRecord1($('#txtid')[0].value);
        }

        function Clear() {
            $("#ddlPost").val('');
            $("#txtName").val('');
            $("#txtJoiningDate").val('');
            $("#txtAddress").val('');
            $("#txtDateofBirth").val('');
            $("#txtEmail").val('');
            $("#txtContact").val('');
            $("#ddlGender").val('');
            $("#ddlMaritalStatus").val('');
            $("#txtEducation").val('');
            $("#txtspecificsubj").val('');
            $("#txtleclimit").val('');
        }
       
    </script>
    <input type="hidden" id="hiddenProfessorId" enableviewstate="true" />
    <input type="hidden" value="HR" class="pageHead" />
   <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       HR >> Professor Master </span>--%>
    <div>
        <table class="data-table" width="100%">
            <tr>
                <td align="center" class="pageheader" valign="middle" rowspan="3">
                    <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio" name="Chknewupdate"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION
                    <input type="radio" value="2" id="rbtUpdation"   class="inputRadio" name="Chknewupdate"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                </td>
            </tr>
        </table>
      
        <table id="tblautocomplete" class="data-table" style="width: 100%;">
           <tr>
            
            <td align="center">
                Sr.No
            </td>
            <td>
                Professor ID
            </td>
            <td>
                Name
            </td>
            <td>
                Contact Number
            </td>
            <td>
                Update
            </td>

            </tr>
        </table>
   
          <table style="width: 70%;" class="table table-bordered" id="tableAdd" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>
            <td>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                display: none;">
               Professor_id
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtid"
                    readonly="readonly"/>
            </td>
        </tr>
        <tr>
           <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Post
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Name
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 225px;" id="txtName" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Address
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td >
                <textarea class="form-control input-sm" style="width: 200px;" rows="2" id="txtAddress"></textarea>
            </td>

               <%--<td  style="width:12%; padding-left:2%; vertical-align: middle; text-align: right;">
                    Blood Group
                   </td>
                    <td>
                     <select class="form-control input-sm" id="txtbloodgrp" style="width: 90px;" >
                   <option value="0">--NULL--</option>
                    <option value="1"> A+</option>
                    <option value="2"> A-</option>
                    <option value="3"> B+</option>
                    <option value="4"> B-</option>
                    <option value="5">AB+</option>
                    <option value="6">AB-</option>
                    <option value="7"> O+</option>
                    <option value="8"> O-</option>
                </select>
                    </td>--%>

          <%--  <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date-of-Birth
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtDateofBirth"
                    placeholder="DD/MM/YYYY" />
            </td>--%>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Contact Number
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 200px;" class="form-control input-sm" id="txtContact" onblur="return ValidateMobNumber('txtContact')" />
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Email ID
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: lowercase;" class="form-control input-sm"
                    id="txtEmail" />
            </td>
        </tr>
       
        <tr>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Gender
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlGender" style="width: 200px;">
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">MALE</option>
                    <option value="2">FEMALE</option>
                </select>
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Marital Status
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlMaritalStatus" style="width: 200px;">
                    <option value="0" selected>--SELECT--</option>
                    <option value="1">MARRIED</option>
                    <option value="2">UNMARRIED</option>
                </select>
            </td>
        </tr>
        <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Qualification
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtEducation" />
            </td>
       <%--    <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Joining Date
                 <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 50px;" id="txtJoiningDate"
                    placeholder="DD/MM/YYYY" />
            </td>--%>
               <%--<td style="width:10%;">
                    Specific Subject
                    SPECIALIZATION
                </td>--%>
                 <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Specialization
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
                <td>
                    <input id="txtspecificsubj" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 200px;" />
                </td>
        </tr>
        <tr>
    <%--     <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Approved By
                 <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
             <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtApproved" />
            </td>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Documents
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
             <input type="text" style="width: 225px; text-transform: uppercase;" class="form-control input-sm"
                    id="txtDocuments" />
            </td>--%>
                   <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Lecture Limit
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
                <td>
                    <input id="txtleclimit" onfocus="DoFocus(this);" maxlength="2" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width:100px;" value="0" />
                </td>

<%--
                <td>
                <b style="color: black">Upload Photo</b>
                </td>
--%>
               

            </tr>
            <td colspan="2">
            </td>
        </tr>
        <tr>
            
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
              
                <input type="button" class="btn btn-primary btn-sm" id="btnClear" value="CLEAR" onclick="Clear();" />
                <input type="button" class="btn btn-primary btn-sm" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    </div>

  
        

</asp:Content>
