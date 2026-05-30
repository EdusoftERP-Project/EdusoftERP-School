<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PhotoUploadMasterEmployee.aspx.cs" Inherits="Master_PhotoUploadMasterEmployee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<%-- <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>--%>
    
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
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
    </style>
     <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />    
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            //var elementName = $('.pageHead').val();
            //$('#pageHead').text(elementName).attr("href", "../MENUS/MasterMenu.aspx");
            //$('#subHead').text('EMPLOYEE PHOTO UPLOAD MASTER');

            $('#wait').hide();
            $('#autocompleteTable').hide();

            $('#txtempname').bind('keyup', function (e) {
                debugger;
                if ($('#txtempname')[0].value != "") {
                    if ($('#txtempname')[0].value.length >= 1) {
                        debugger;
                        fngetempnameOnKeyPress($('#txtempname'));
                    }
                }
            });
            //            $('#txtstudent').bind('keyup', function (e) {
            //                if ($('#txtstudent')[0].value != "") {
            //                    if ($('#txtstudent')[0].value.length >= 1) {
            //                        fngetStudentCode($('#txtstudent'));
            //                    }
            //                }
            //            });


            //            $('#txtstudent').bind('keydown', function (e) {
            //                var key = e.which;
            //                if (key == 13) {
            ////                    e.preventDefault();
            ////                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value != "YYY") {
            ////                        if ($('#txtstudent')[0].value.length < 5) {
            ////                            fngetdataOnStudentCodeEnter();
            //                            $('#btnsubmit').focus();
            //                        }
            //                    }
            //                }
            //            });
        });

        function fngetempnameOnKeyPress(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "PhotoUploadMasterEmployee.aspx/GetempnameOnKeyEnter",
                data: "{empname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $(control).autocomplete({
                        source: msg.d, selectFirst: true,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });
        }

        function fngetempname(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/Getempname",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });
        }
        function ClearForm() {
            $('#autocompleteTable').hide();
            //            $('#txtstudent')[0].value = "YYY";
            $('#txtempname')[0].value = "YYY";
            deleteRow('autocompleteTable');
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#ddlyear').focus();
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
        }
        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "PhotoUploadMasterEmployee.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=UploadPhoto.xls', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

        function fngetdata() {
            debugger;
            $('#wait').show();
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{empname:'" + $('#txtempname')[0].value + "',checkbtn:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url: "PhotoUploadMasterEmployee.aspx/GetFeeReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#autocompleteTable').show();
                                addTableRow('#autocompleteTable', msg);
                                $('#wait').hide();
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);
                            } else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlyear').focus();
                                });
                            }
                        }

                    }
                },
                error: function (msg) {
                    $('#wait').hide();
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }


        function addTableRow(jQtable, msg) {
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            if ($("#txtempname")[0].value.length <= 3)
                $("#tdname").show();
            else
                $("#tdbatch").hide();

            for (var z = 0; z < msg.d.length; z++) {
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
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%; display:none;'align='left'>";
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                tds += "</td>";
                                tds += "<td style='width:10%;'align='left'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:15%;' align='left'>";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";

                                break;
                            case 2:
                                tds += "<td style='width:25%;'align='left' >";
                                if (z == 0)
                                    tds += msg.d[z].Name;
                                else
                                    if (msg.d[z].Name != msg.d[z - 1].Name)
                                        tds += msg.d[z].Name;
                                    else
                                        tds += "-";
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:15%;' align='left'>";
                                tds += msg.d[z].Destination;
                                tds += "</td>";

                                break;
                            case 4:
                                tds += "<td style='width:15%;' align='left'>";
                                tds += msg.d[z].ContactNo;
                                tds += "</td>";

                                break;
                            //case 5:
                            //    tds += "<td style='width:20%;' align='left'>";
                            //    var imgPath = msg.d[z].Imagepath;
                            //    if (!imgPath || imgPath.trim() === "") {
                            //        imgPath = "/Images/Staff/NoPhoto.jpg";
                            //    }
                            //    tds += "<img style='width:100px; height:100px;' alt='img_" + msg.d[z].StudentCode +
                            //        "' id='img_" + msg.d[z].StudentCode +
                            //        "' src='" + imgPath + "' onclick='javascript:return 0;' />";
                            //    tds += "<input type='file' id='image_" + msg.d[z].StudentCode + "_leaving' " +
                            //        "onchange='fnImagesave(this, " + msg.d[z].StudentCode + ")' />";
                            //    tds += "</td>";
                            //    break;

                            // This is inside the addTableRow function
                            case 5:
                                tds += "<td style='width:20%;' align='left'>";
                                var imgPath = msg.d[z].Imagepath;

                                if (!imgPath || imgPath.trim() === "") {
                                    imgPath = "/Images/Staff/NoPhoto.jpg";
                                }

                                // --- THIS IS THE FIX ---
                                var d = new Date();
                                var cacheBustURL = imgPath + "?" + d.getTime();

                                // Don't add cache-buster to the default "NoPhoto" image
                                if (imgPath === "/Images/Staff/NoPhoto.jpg") {
                                    cacheBustURL = imgPath;
                                }
                                // --- END OF FIX ---

                                tds += "<img style='width:100px; height:100px;' alt='img_" + msg.d[z].StudentCode +
                                    "' id='img_" + msg.d[z].StudentCode +
                                    "' src='" + cacheBustURL + "' onclick='javascript:return 0;' />"; // <-- Use the new URL with timestamp

                                tds += "<input type='file' id='image_" + msg.d[z].StudentCode + "_leaving' " +
                                    "onchange='fnImagesave(this, " + msg.d[z].StudentCode + ")' />";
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


        //for image
        function fnImagesave(image, Id) {
            debugger;
            var fileUpload = $("#" + image.id).get(0);

            var imgpath = fileUpload;
            var img = imgpath.files[0].size;
            var imgsize = img / 1024;
            debugger;
            //if (imgsize > 100) {
            //    jAlert("Image size is too large please, select image size less than <b>100 kb</b>", "Warning Message", function () {
            //        $('#image_' + Id)[0].value = "";
            //    });
            //    return false;
            //}

            var files = fileUpload.files;
            var imags = files[0].name;
            var data = new FormData();
            for (var i = 0; i < files.length; i++) {
                data.append("file" + i, files[i]);   // use a fixed key, not file name
            }
            data.append("staffId", Id);   // ✅ send StaffId to backend

            $.ajax({
                url: "FileHandler.ashx",
                type: "POST",
                data: data,
                contentType: false,
                processData: false,
                //success: function (file, response) {
                //    debugger;
                //    if (response != "Error") {
                //        $('#HiddenPhoto')[0].value = "../Images/Staff/" + Id + ".jpg";
                //        $("#img_" + Id)[0].src = "../Images/Staff/" + Id + ".jpg";
                //        fnInsertImage(Id);
                //    }
                //},
                success: function (file, response) {
                    debugger;
                    if (response != "Error") {
                        // This is correct. The hidden field should store the clean database path.
                        $('#HiddenPhoto')[0].value = "../Images/Staff/" + Id + ".jpg";

                        // --- THIS IS THE FIX ---
                        // Create a new Date object to get the current time.
                        var d = new Date();

                        // Set the image src and append the current time as a query string.
                        // This makes the URL unique (e.g., ".../123.jpg?167888654321")
                        // and forces the browser to download the new image.
                        $("#img_" + Id)[0].src = "../Images/Staff/" + Id + ".jpg?" + d.getTime();
                        // --- END OF FIX ---

                        fnInsertImage(Id);
                    }
                },
                error: function (err) {
                    alert(err.statusText)
                }
            });
        }
        function fnInsertImage(Id) {
            debugger;
            if ($('#HiddenPhoto')[0].value == "") {
                jAlert('Please select Image', 'Information Message', function (r) {
                    $('#txtempname').focus();
                });
                return;
            }
            var ListDetails =
                [
                    Id,
                    $('#HiddenPhoto')[0].value
                ];
            //$('#btnsubmit').prop('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax
                ({
                    type: "POST",
                    data: jsonText,
                    url: "PhotoUploadMasterEmployee.aspx/InsertupdateDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != "Error" && msg.d != "") {
                            switch (msg.d) {
                                case "100":
                                    jAlert('Image Inserted successfully.', 'Information Message', function (r) {
                                        $('#image_')
                                    });
                                    break;
                                case "50":
                                    jAlert('Error occured while inserting Image.', 'Information Message', function (r) {
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured', 'Information Message', function (r) {
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Information Message', function (r) {
                        });
                        return;
                    }
                });
        }
        //        function fnInsertImage(Id) {
        //            debugger;
        //            if ($('#HiddenPhoto')[0].value == "") {
        //                jAlert('Please select Image', 'Information Message', function (r) {
        //                    $('#txtempname').focus();
        //                });
        //                return;
        //            }
        //            var ListDetails =
        //             [
        //             Id,
        //             $('#HiddenPhoto')[0].value
        //             ];
        //            $('#btnsubmit').prop('disabled', 'disabled');
        //            var jsonText = JSON.stringify({ ilist: ListDetails });

        //            $.ajax
        //            ({
        //                type: "POST",
        //                data: jsonText,
        //                url: "PhotoUploadMasterEmployee.aspx/InsertupdateDetails",
        //                contentType: "application/json; charset=utf-8",
        //                dataType: "json",
        //                success: function (msg) {
        //                    debugger;
        //                    if (msg.d != "Error" && msg.d != "") {
        //                        switch (msg.d) {
        //                            case "100":
        //                                jAlert('Document Inserted successfully.', 'Information Message', function (r) {
        //                                    $('#image_')
        //                                });
        //                                break;
        //                            case "50":
        //                                jAlert('Error occured while inserting Image.', 'Information Message', function (r) {
        //                                });
        //                                break;
        //                        }
        //                    }
        //                    else {
        //                        jAlert('Error occured', 'Information Message', function (r) {
        //                        });
        //                        return;
        //                    }
        //                },
        //                error: function (msg) {
        //                    jAlert('Error Description:' + msg.d, 'Information Message', function (r) {
        //                    });
        //                    return;
        //                }
        //            });
        //        }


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

        function fnGetPage() {
            myfunction($("#myfancy"));
        }
        function fnGetMailPage() {
            myfunction($("#myfancymail"));
        }
        function myfunction(me) {
            $(me).fancybox({
                'autoScale': false,
                'width': '1000',
                'transitionIn': 'elastic',
                'transitionOut': 'elastic',
                'speedIn': 500,
                'speedOut': 300,
                'autoDimensions': true,
                'centerOnScroll': true // remove the trailing comma!!
            }).click();

        }



    </script>
    <input type="hidden" value="Master" class="pageHead" />
     <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
      <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Upload Staff Photo </span>--%>
    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/SMS_EMAIL/Single_SMS.aspx"></a><a data-fancybox-type="iframe" id="myfancymail"
            class="fancybox" style="display: none;" href="../SMS/SMS_EMAIL/Single_MAIL.aspx">
        </a>
    <a href="#" class="goto-to-bottom" onmouseover=' this.style.color="#006699"' onmouseout=' this.style.color="rgba(68, 150, 197, 0.45)"'>
        <i class="fa fa-arrow-circle-down fa-4x"></i></a>
    <div class="RightColumn" id="testparent">

    <div  class="header"style="color:White;padding-left:0px;font-family: Book Antiqua;">
    <center><table id="table1">
         <tr >
            <td colspan="4" >
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
               <span style="color:white">ADD</span> 
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" />
                <span style="color:white">UPDATE</span>
            </td>
        </tr>
        </table></center>
    </div>
        

       <table style="width: 90%; font-family:Book Antiqua" class="data-table" id="tableAdd" align="center"
      border="0">
            
        
            <tr>
                <td  align="right" style="width:41%;">
                 Employee Name :&nbsp;&nbsp;
                </td>
                <td >
                    <input id="txtempname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY"/> 
               </td>
            
                <td align="left" style="width:41%;"> <span style="color:Red;text-align:center; ">ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;EMPLOYEE</span>  </td>                
            </tr>
            
         
            <tr>
                <td colspan="4" align="center">
                    <input class="btn btn-github" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
               <%--     <input class="btn btn-github" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="btn btn-github" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="window.location='Downloadfile.aspx?Heading=Pending Fee Register&column=3'" />--%>
                    <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="window.location='PhotoUploadMasterEmployee.aspx'" />
                    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='MasterMenu.aspx'" />
                </td>
            </tr>
           
        </table>
        <table id="autocompleteTable" class="table table-condensed" style="width: 100%; font-family:Book Antiqua">
            <tr style="color:Blue">
                <td style="width: 5%; display:none;">
                    <input id="chkselectall" type="checkbox" />
                </td>
                <td style="width: 10%; font-weight: bold; font-size: small;">
                    Sr No
                </td>
                <td style="width: 15%; font-weight: bold; font-size: small;">
                    Staff ID
                </td>
                <td style="width: 25%; font-weight: bold; font-size: small;">
                   Employee Name
                </td>
                <td style="width: 15%; font-weight: bold; font-size: small;">
                   Designation
                </td>
                 <td style="width: 15%; font-weight: bold; font-size: small;">
                 Contact No
                </td>
                 <td style="width: 20%; font-weight: bold; font-size: small;">
                Photo Upload
                </td>
            </tr>
        </table>
       
        <div id="test">
        </div>
    </div>
  
    <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: #000000;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
    </div>
    <a href="#" class="back-to-top" onmouseover=' this.style.color="#006699"' onmouseout=' this.style.color="rgba(68, 150, 197, 0.45)"'>
        <i class="fa fa-arrow-circle-up fa-4x"></i></a>

</asp:Content>

