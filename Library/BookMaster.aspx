<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BookMaster.aspx.cs" Inherits="LIBRARY_BookMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--script stard--%>
     <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
   

    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>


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

    <script type="text/javascript" language="javascript">
        var AllAuthors = "";
        $(document).ready(function () {
            debugger;


            $('#wait').hide();
            fnGetCategory();
            fngetPublication();
            //fngetBooktype();
            fngetDepartment();
            fngetDate();
            fngetRacknumber();

            fnGetAllAuthor();

            var array;
            array = new Array("GOOD", "LOST", "DAMAGED");
            autocomplete($('#txtstatus'), array);
            
            $('#txtbookname').focus();
            $('#txtbookcode').bind('keyup', function (e) {
                if ($('#txtbookcode')[0].value != "") {
                    if ($('#txtbookcode')[0].value.length >= 1) {
                        fngetBookcode($('#txtbookcode'));
                    }
                }
            });            

            $('#txtbookcode').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('input[name=radiobutton]:checked').val() == "2") {
                        if ($('#txtbookcode')[0].value != "") {
                            fnGetExistingDetails();
                        }
                    }
                }
            });
            $('#txtbookcodename').bind('keyup', function (e) {
                if ($('#txtbookcodename')[0].value != "") {
                    if ($('#txtbookcodename')[0].value.length >= 1) {
                        fngetBookcode($('#txtbookcodename'));
                    }
                }
            });
            $('#txtbookcodename').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('input[name=radiobutton]:checked').val() == "3") {
                        if ($('#txtbookcodename')[0].value != "") {
                            if ($('#txtbookcodename')[0].value.length < 3) {
                                fngetdataOnBatchCodeEnter();
                            }
                            else
                                fngetdatafordelete();
                        }
                    }
                }
            });



            //            $('#txtbookcodename2').bind('keydown', function (e) {
            //                if (LTrim($('#txtbookcodename2')[0].value) != "") {
            //                    if ($('#txtbookcodename2')[0].value.length >= 1) {
            //                        getFilteredData();
            //                    }
            //                }
            //            });


            //            $('#txtSearchAcceession').bind('keydown', function (e) {
            //                if (LTrim($('#txtSearchAcceession')[0].value) != "") {
            //                    getFilteredDataByAccession();
            //                }
            //            });


            $('#txtbookcodename2').bind('keydown', function (e) {
                if (LTrim($('#txtbookcodename2')[0].value) != "") {
                    if ($('#txtbookcodename2')[0].value.length >= 1) {
                        fnGetTitle();
                    }
                }
            });

            $('#txtSearchAcceession').bind('keydown', function (e) {
                if (LTrim($('#txtSearchAcceession')[0].value) != "") {
                    fnGetAccession();
                }
            });

            $('#ddlcategory').bind('change', function () {
                //                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetBooktype($('#ddlcategory option:selected').text());
                }
                $('#ddlbooktype').get(0).options.length = 0
                $('#ddlbooktype').get(0).options[0] = new Option("Select", "0");
            });

        });

        function getFilteredData() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BookMaster.aspx/GetBookByName",
                data: "{bkName: '" + $('#txtbookcodename2')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                success: function (msg) {
                    //console.log('Successful!');
                    if (msg.d != null && msg.d != "null") {
                        if (msg.d.length > 0) {
                            deleteRow("autocompleteTable");
                            $('#wait').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#wait').hide();
                        }
                    }
                },
                error: function (msg) {
                    console.log('Error while fetching records..' + msg.d);
                }
            });
        }



        function getFilteredDataByAccession() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BookMaster.aspx/GetBookByAccession",
                data: "{Accession: '" + $('#txtSearchAcceession')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                success: function (msg) {
                    if (msg.d != null && msg.d != "null") {
                        if (msg.d.length > 0) {
                            deleteRow("autocompleteTable");
                            $('#wait').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#wait').hide();
                        }
                    }
                },
                error: function (msg) {
                    console.log('Error while fetching records..' + msg.d);
                }
            });
        }

        function fngetDate() {
            debugger;
            var d = new Date().getDate();
            var m = new Date().getMonth() + 1; // JavaScript months are 0-11
            var y = new Date().getFullYear();

            //$("[id$=txtdate]").val(d + "/" + m + "/" + y);
           // $("[id$=txtdate]").datepicker({ weekStart: 1, dateFormat: 'dd/mm/yy' });

            $("[id$=txtdate1]").val(d + "/" + m + "/" + y);
            $("[id$=txtdate1]").datepicker({ weekStart: 1, dateFormat: 'dd/mm/yy' });

            $("[id$=txtdate3]").val(d + "/" + m + "/" + y);
            $("[id$=txtdate3]").datepicker({ weekStart: 1, dateFormat: 'dd/mm/yy' });
            
          
        }

        function UpdateRecord(BatchCode) {
            debugger;
            //alert("ID: " + BatchCode);
            $.ajax({
                type: "POST",
                url: "BookMaster.aspx/GetExistingBookDetails",
                //data: "{id:" + id + "}",
                data: "{BookCode:'" + BatchCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#autocompleteTable').hide();
                        $('#table2').hide();
                        AssignvalueTextBoxes(msg.d[0]);
                        $('#table1').show();
                        $('#btnsubmit').val('Update');
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) {

                        });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) {

                    });
                }
            });
        }

//        function validateDate(FromDate, FieldName) {
//            if (FromDate != "") {
//                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
//                if (filter.test(FromDate)) {
//                }
//                else {
//                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
//                        $(FieldName)[0].value = "";
//                        $(FieldName).focus();
//                    });
//                }
//            }
//        }
        function OnRadioClick(ratio) {
            debugger;
            $('#txtbookcodename').hide();
            $('#txtbookcodename2').hide();

            $('#hiddenID')[0].value = "";
            
            //$('#tdtotal')[0].innerHTML = "";
            

            $('#table1 input:text').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });
            $('#btnsubmit').prop('disabled', null);

            fnGetCategory();
            fngetDate();
            $('#txtbookcode')[0].value = "B00000000";
            if (ratio.value == "3") {
                debugger;
                
                $('#txtbookcodename').hide();
                $('#txtbookcodename2').show();
                $('#autocompleteTable').show();

                //To Disable on RadioClick
                //$('#txtbookcodename2')[0].value = "";
                // $('#wait').show();
                //getAllBooks();
                
                
                deleteRow('autocompleteTable');
                $('#table1').hide();
                $('#table2').show();
                $('#txtbookcodename')[0].value = "";
                $('#txtbookcodename').focus();
            }
            else {
                
                $('#table1').show();

                $('#table2').hide();

                $('#autocompleteTable').hide();

                if (ratio.value == "2") {
                    
                    $('#txtbookcodename').hide();
                    $('#txtbookcodename2').show();
                    

                    // Hide Table01
                    $('#table1').hide();
                    $('#table2').show();
                    deleteRow('autocompleteTable');
                    $('#autocompleteTable').show();

                    //To Disable on RadioClick
                    //$('#wait').show();
                    // getAllBooks();
                    //$('#txtbookcodename2')[0].value = "";

                  
                }
                if (ratio.value == "2") {
                    $('#rbtexisting').attr('checked', 'checked');
                    $('#rbtnew').prop('checked', null);
                    //$('#txtbookcode')[0].value = "";
                    //$('#btnsubmit')[0].value = "Update";
                    //$('#txtbookcode').prop('disabled', null);
                    //$('#txtbookcode').focus();
                }
                else {

                    //window.location.reload();
                    $("#TexGST")[0].value = "18";
                    $('#btnsubmit')[0].value = "Submit";
                    $('#rbtnew').attr('checked', 'checked');
                    $('#rbtexisting').prop('checked', null);
                    $('#txtbookcode').attr('disabled', 'disable');
                    $('#txtbookname').focus();
                }
             }

        }

        function getAllBooks() {
            debugger;
            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "BookMaster.aspx/getAllBooks",
                //data: "{}",
                data: "{Title:'" + $("#txtbookcodename2")[0].value + "',Code:'" + $("#txtSearchAcceession")[0].value + "',Dept:'" + $("#ddlSearchDept option:selected").val() + "',Pub:'" + $("#ddlSearchPub option:selected").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    deleteRow("autocompleteTable");
                    addTableRow('#autocompleteTable', msg);
                    $('#wait').hide();
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        $('#txtbookcodename').focus();
                    });
                    return;
                }
            });
        }



        function fngetBookcode(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBooks",
                data: "{BookName:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $(control).autocomplete({ source: msg.d,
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

        function fninsertBookDetails() {
            debugger;

            //$('#btnsubmit').prop('disabled', true);
            AllAuthors = "";
//            if ($('#txtracknumber')[0].value != "0") {
//                fnCheckRackSpace();
//            }
//            else {
//                jAlert('Please Select Rack', 'Warning Message', function (r) {
//                    $('#txtracknumber').focus();
//                });
//                return;
//            }


            if ($('#txtbookname')[0].value == "") {
                jAlert('Please enter book name', 'Alert', function (r) {
                    $('#txtbookname').focus();
                });
                return;
            }
            GetSelectedAuthors();
            if (AllAuthors == "") {
                jAlert('Please select Author', 'Alert', function (r) {
                });
                return;
            }
            if ($('#ddlcategory option:selected').val() == "0" || $('#ddlcategory option:selected').text().toLowerCase().trim() == "select") {
                jAlert('Please select category', 'Alert', function (r) {
                    $('#ddlcategory').focus();
                });
                return;
            }
            if ($('#ddlbooktype option:selected').val() == "0" || $('#ddlbooktype option:selected').text().toLowerCase().trim() == "select") {
                jAlert('Please select book type', 'Alert', function (r) {
                    $('#ddlbooktype').focus();
                });
                return;
            }
            if ($('#ddlpublication option:selected').val() == "0" || $('#ddlpublication option:selected').text().toLowerCase().trim() == "select") {
                jAlert('Please select Publication', 'Alert', function (r) {
                    $('#ddlpublication').focus();
                });
                return;
            }
            
            if ($('#txtvol')[0].value == "0" || $('#txtvol')[0].value == "") {
                jAlert('Please Enter vol', 'Alert', function (r) {
                    $('#txtvol').focus();
                });
                return;
            }
            if ($('#txtpage')[0].value == "0" || $('#txtpage')[0].value == "") {
                jAlert('Please Enter page', 'Alert', function (r) {
                    $('#txtpage').focus();
                });
                return;
            }
            if ($('#txtsource')[0].value == "0" || $('#txtsource')[0].value == "") {
                jAlert('Please Enter source', 'Alert', function (r) {
                    $('#txtsource').focus();
                });
                return;
            }
            if ($('#txtstatus option:selected').val() == "0" || $('#txtstatus option:selected').text().toLowerCase().trim() == "select") {
                jAlert('Please select status', 'Alert', function (r) {
                    $('#txtstatus').focus();
                });
                return;
            }
            if ($('#ddldepartment option:selected').val() == "0" || $('#ddldepartment option:selected').text().toLowerCase().trim() == "select") {
                jAlert('Please select department', 'Alert', function (r) {
                    $('#ddldepartment').focus();
                });
                return;
            }
            if ($('#txtprice').val() == "" || $('#txtprice').val() == "0" || $('#txtprice').val() == "0.00") {
                jAlert('Please enter book price', 'Warning Message', function (r) {
                    $('#txtprice').focus();
                });
                return;
            }
            if ($('#txtquantity').val() == "" || $('#txtquantity').val() == "0" || $('#txtquantity').val() == "0.00" || $('#txtquantity').val() == "000") {
                jAlert('Please enter book quantity', 'Warning Message', function (r) {
                    $('#txtquantity').focus();
                });
                return;
            }
            if ($('#txtracknumber')[0].value == "0") {
                jAlert('Please Select Rack', 'Alert', function (r) {
                    $('#txtracknumber').focus();
                });
                return;
            }

           

            debugger;
            if (parseFloat($("#hiddenAvailableonRack")[0].value) < parseFloat($('#txtquantity')[0].value)) {
                var Avail = $("#hiddenAvailableonRack")[0].value;
                jAlert('Rack has space for only ' + Avail + ' books.', 'Warning Message', function (r) {
                    $('#txtbookname').focus();
                });
                return;
            }

            

            

            
            

            

            

            
            debugger;
            var usedbook = 0;
            if ($("#ctl00_ContentPlaceHolder1_chkusedbook").is(":checked")) {
                usedbook = 1;
            }

            var ListDetails = [
               $('#hiddenID')[0].value,                                                       //0
               $('#txtdate1')[0].value,                                                      //1
               $('#txtbookcode')[0].value,                                                  //2
               $('#txtbookname')[0].value,                                                 //3
               AllAuthors,
               //$('#ddlAuthor option:selected').val(),                                     //4
               $('#ddlcategory option:selected').val(),                                  //5
               $('#ddlbooktype option:selected').val(),                                 //6
               $('#ddlpublication option:selected').val(),                             //7
               $('#txtEDITION')[0].value,                                             //8
               $('#txtyear')[0].value,                                               //9
               $('#txtvol')[0].value,                                               //10
               $('#txtpage')[0].value,                                             //11
               $('#txtsource')[0].value,                                          //12
               $('#txtstatus')[0].value,                                         //13
               $('#txtdate')[0].value,                                          //14
               $('#ddldepartment option:selected').val(),                      //15
               $('#ddlbmtech option:selected').val(),                         //16
               $('input[name=ctl00$ContentPlaceHolder1$chkusedbook]:checked').val(),                      //17
               $('#txtprice')[0].value,                                     //18
               $('#txtquantity')[0].value,                                 //19
               $('#tdtotal')[0].innerHTML,                                //20
               $('#txtbillno')[0].value,                                 //21
               $('#txtdate3')[0].value,                                 //22
               $('#txtracknumber')[0].value,                           //23
               $('#txtISBN')[0].value,                                //25
               $('input[name=radiobutton]:checked').val(),           //24
               $('#TexGST')[0].value,
               $('#txtnewtitle')[0].value,
               usedbook,
               AllAuthors
               ];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "BookMaster.aspx/InsertupdateBookDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "-2":
                                    jAlert('Book already exists.', 'Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtbookname').focus();
                                    });
                                    break;
                                case "-3":
                                    jAlert('Book Master Updated.', 'Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                                case "-10":
                                    jAlert('Error Occured please try again', 'Message', function (r) {
                                        window.location.reload();
                                    });
                                    break;
                                case "0":
                                case "-1":
                                case "null":
                                    jAlert('Book not Updated.', 'Message', function (r) {
                                    });
                                    break;
                                default:
                                    jAlert('Book Master Inserted.', 'Information Message', function (r) {
                                        $('#txtbookcode')[0].value = msg.d;
                                        window.location.reload();
                                    });
                                    break;

                            }
                        }
                        else {
                            jAlert('Error occured while inserting book details', 'Error Message', function (r) {
                                //ClearForm();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            //ClearForm();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        //ClearForm();
                    });
                    return;
                }
            });
        }

        function fnGetExistingDetails() {
            debugger;
            if ($('#txtbookcode')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtbookcode').focus();
                });
                return;
            }

            var loc_array = $('#txtbookcode')[0].value.split('|');
            $('#txtbookcode')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "BookMaster.aspx/GetExistingBookDetails",
                data: "{BookCode:'" + $('#txtbookcode')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxes(msg.d[0]);
                    } else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtcategoryName').focus(); });

                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtbatchno').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
            debugger;
            $('#txtbookcode')[0].value = item.ClassGroup;
            $('#txtbookname')[0].value = item.BookName;

            deleteRow('CodeTable');
            fnGetCreateTable(item.Author);
            

            $('#txtISBN')[0].value = item.ISBN;

            if (item.Category == "" || item.Category == "null") {
                $('#ddlcategory').val(item.Category);
            }
            else {
                //$('#ddlcategory').val(item.Category).attr('selected', 'true');
                $('#ddlcategory')[0].value = item.Category;
            }

            if (item.SubCaste == "" || item.SubCaste == "null") {
                //$('#ddlbooktype').val(item.SubCaste);
                alert('a');
                $('#ddlcategory').val(item.SubCaste);
            }
            else {
                //$('#ddlcategory').val(item.Category).attr('selected', 'true');
                $('#ddlbooktype')[0].value = item.SubCaste;
            }
            if (item.CreatedDate == "" || item.CreatedDate == "null") {
                $('#ddldepartment').val(item.CreatedDate);
            }
            else {
                //$('#ddlcategory').val(item.Category).attr('selected', 'true');
                $('#ddldepartment')[0].value = item.CreatedDate;
            }
            
            //     $('#ddlcategory').val(item.Category);

            $('#txtdate')[0].value = item.Date;
            $('#txtdate1')[0].value = item.BankName;
            $('#txtdate3')[0].value = item.BranchName;
            $('#txtyear')[0].value = item.PublishYear;
            $('#ddlpublication')[0].value = item.Publication;
            $('#txtEDITION')[0].value = item.Caste;
            $('#txtvol')[0].value = item.RailNative;
            $('#txtpage')[0].value = item.RailLocal;
            $('#txtsource')[0].value = item.NativeAddress;
            $('#txtstatus')[0].value = item.LocalAddress;
            $('#ddlbmtech')[0].value = item.ChequeDate;

            if (item.BirthPlace == "1") {
                $('#ctl00_ContentPlaceHolder1_chkusedbook').attr('checked', true);
                $('#ctl00_ContentPlaceHolder1_chkusedbook').val(1);
            }
            else {
                $('#ctl00_ContentPlaceHolder1_chkusedbook').attr('checked', false);
                $('#ctl00_ContentPlaceHolder1_chkusedbook').val(0);
            }

            $('#txtprice')[0].value = item.TutionFee;
            $('#txtquantity')[0].value = item.Quantity;

            $('#TexGST')[0].value = item.BirthDate;

            $('#tdtotal')[0].innerHTML = item.TotalFee;
            $('#txtbillno')[0].value = item.DueDate;


            $('#hiddenID')[0].value = item.ID;
            $('#txtracknumber')[0].value = item.Remark1;
            $('#txtnewtitle')[0].value = item.Gender;
            $('#txtbookname').focus();
        }

        function fnCheckRackSpace() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BookMaster.aspx/GetBooksOnRack",
                data: "{RackNo:'" + $('#txtracknumber')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    var a = msg.d;
                    //$("#hiddenAvailableonRack")[0].value = msg;

                    $("#hiddenAvailableonRack").val(JSON.parse(msg.d)[0].AvailbleSpace)
                },
                error: function (msg) {
                    debugger;
                    jAlert("Maximum books not found for the Rack", "Message", function (r) { 
                    });
                }
            });
        }

        //on batchcode enter
        function fngetdatafordelete() {
            debugger;
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $('#txtbookcodename')[0].value.split('|');
            $('#txtbookcodename')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "BookMaster.aspx/GetExistingBookDetails",
                data: "{BookCode:'" + $('#txtbookcodename')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#table1').show();
                                addTableRow('#autocompleteTable', msg);
                                
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtbookcodename').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#txtcategoryName').focus();
                }
            });
        }


        //on batchcode enter
        function fngetdataOnBatchCodeEnter() {
            debugger;
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $('#txtbookcodename')[0].value.split('|');
            $('#txtbookcodename')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "BookMaster.aspx/GetExistingBookOnEnter",
                data: "{BookCode:'" + $('#txtbookcodename')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtbookcodename').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#txtbookcodename').focus();
                }
            });
        }


        function PromptAlert(BatchCode) {
            debugger;
            jConfirm('Are u sure, wants to delete this book', 'Prompt for deletion', function (r) {
                if (r) {
                    fndeletebook(BatchCode);
                }
            });
        }


        //add /del col in table
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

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

                    for (var i = 0; i <= n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].BookName;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Author;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Category;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Publication;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;
                            //case 6:
                            //    tds += "<td style='width:5%;'align='center' >";
                            //    if ($('#rbtexisting').is(':checked')) {
                            //        tds += "<a href='#' onclick=UpdateRecord('" + msg.d[z].BatchCode + "') class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                            //    }
                            //    else if ($('#rbtdelelation').attr("selected", true)) {
                            //        tds += "<a href='#' onclick=PromptAlert('" + msg.d[z].BatchCode + "') class='btn btn-info btn-xs'><b>delete</b>&emsp;<span class='glyphicon glyphicon-delete'></span></a>"
                            //    }
                            //    tds += "</td>";
                            //    break;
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

        function fndeletebook(ID) {
            debugger;
            $.ajax(
               {
                   type: "POST",
                   url: "BookMaster.aspx/DeleteBook",
                   data: "{BookCode:'" + $('#txtbookcodename')[0].value + "',ID:'" + ID + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       switch (msg.d) {
                           case "100":
                               jAlert('Book deleted successfully', 'Record deleted', function (r) {
                                   getAllBooks();
                               });
                               break;
                           case "50":
                               jAlert('Book transaction details exists,Can not delete book.', 'Record not deleted', function (r) { $('#txtbatchcode').focus() });
                               break;
                           case "0":
                           case "-1":
                               jAlert('Book not deleted.', 'Record not deleted', function (r) { });
                               break;
                       }
                   },
                   error: function () {
                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                   }
               });
        }
        function fnGetCategory() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BookMaster.aspx/GetCategoryDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddlcategory').get(0).options.length = 0
                        $('#ddlcategory').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddlcategory').get(0).options[$('#ddlcategory').get(0).options.length] = new Option(item.Category, item.ID);
                        });
                    }
                    else {
                        jAlert('Please create category master', 'Information Message', function (r) {
                            $('#ddlcategory').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }

        function fngetPublication() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BookMaster.aspx/GetpublicationDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddlpublication').get(0).options.length = 0
                        $('#ddlpublication').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddlpublication').get(0).options[$('#ddlpublication').get(0).options.length] = new Option(item.Category, item.ID);
                            //$('#ddlpublication').get(0).options[$('#ddlpublication').get(0).options.length] = new Option(item.Category, item.Address);
                        });


                        //For Search
                        $('#ddlSearchPub').empty();
                        $('#ddlSearchPub').get(0).options[0] = new Option("YYY", "YYY");
                        $.each(msg.d, function (index, item) {
                            $('#ddlSearchPub').get(0).options[$('#ddlSearchPub').get(0).options.length] = new Option(item.Category, item.ID);
                        });


                    }
                    else {
                        jAlert('Please create category master', 'Information Message', function (r) {
                            $('#ddlpublication').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }

        function fngetBooktype(Category) {
            debugger;
            $.ajax({
                type: "POST",
                url: "BookMaster.aspx/GetBooktypeDetails",
                data: "{Category_ID:'" + $('#ddlcategory option:selected').val() + "',Category_Name:'" + $('#ddlcategory option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddlbooktype').get(0).options.length = 0
                        $('#ddlbooktype').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddlbooktype').get(0).options[$('#ddlbooktype').get(0).options.length] = new Option(item.Address, item.ID);
                        });
                    }
                    else {
                        jAlert('Please create category master', 'Information Message', function (r) {
                            $('#ddlbooktype').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }


        function fngetDepartment() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BookMaster.aspx/GetDepartmentDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddldepartment').get(0).options.length = 0
                        $('#ddldepartment').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddldepartment').get(0).options[$('#ddldepartment').get(0).options.length] = new Option(item.Category, item.ID);
                        });

                        //For Updation
                        $('#ddlSearchDept').empty();
                        $('#ddlSearchDept').get(0).options[0] = new Option("YYY", "YYY");
                        $.each(msg.d, function (index, item) {
                            $('#ddlSearchDept').get(0).options[$('#ddlSearchDept').get(0).options.length] = new Option(item.Category, item.ID);
                        });


                    }
                    else {
                        jAlert('Please create category master', 'Information Message', function (r) {
                            $('#ddldepartment').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }


        function fnGetAllAuthor() {
            //alert('aa');
            $.ajax({
                type: "POST",
                data: "{}",
                url: "AuthorMaster.aspx/GetAuthorList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "[]") {
                        jAlert("Please create Author Master first", "Message", function (r) {
                        });
                    }
                    else {
                        $.each(JSON.parse(msg.d), function (index, obj) {
                            $("#ddlAuthor").append("<option value='" + obj.Author + "'>" + obj.Author + "</option>");
                        });
                    }
                },
                error: function (msg) {
                }
            });
        }


        //onblur calculation
        function onblurCalculation(fld) {
            debugger;
            fld.className = 'normalfld';
            if (fld.value == "")
                fld.value = "0.00";
            var totalamount;
            totalamount = parseInt($('#txtquantity')[0].value == "" ? "0" : $('#txtquantity')[0].value) * parseFloat($('#txtprice')[0].value);
            var Gst = (parseInt($('#TexGST')[0].value)*  totalamount)/100;
            

            $('#tdtotal')[0].innerHTML = totalamount + Gst;

            if ($('#tdtotal')[0].innerHTML.indexOf('.') == -1) {
                $('#tdtotal')[0].innerHTML = totalamount + Gst + ".00";
            }
            if (fld.id != "txtquantity")
                if (fld.value.indexOf('.') == -1) {
                    fld.value = fld.value + ".00";
                }
            }

            //Rack NO Ddl

            function fngetRacknumber() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "Periodical_record_register_entry.aspx/GetrackDetails",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0) {
                            $('#txtracknumber').get(0).options.length = 0
                            $('#txtracknumber').get(0).options[0] = new Option("Select", "0");
                            $.each(msg.d, function (index, item) {
                                $('#txtracknumber').get(0).options[$('#txtracknumber').get(0).options.length] = new Option(item.Category, item.ID);
                            });
                        }
                        else {
                            jAlert('Please create rack category master', 'Information Message', function (r) {
                                $('#txtracknumber').focus();
                            });
                        }
                    },
                    error: function (msg) {
                        jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                            $('#ddlclass').focus();
                        });
                        return;
                    }
                });
            }

//===============================================================Author AutoTable=============================================================

            function deleteRowCodeTable(tableID, isCheck) {
                debugger;
                try {
                    var table = document.getElementById(tableID);
                    var rowCount = table.rows.length;

                    for (var i = 0; i < rowCount; i++) {
                        var row = table.rows[i];
                        if (isCheck == 1) {
                            var chkbox = row.cells[0].childNodes[0];
                            if (null != chkbox && true == chkbox.checked) {
                                table.deleteRow(i);
                                rowCount--;
                                i--;
                            }
                        } else {
                            table.deleteRow(i);
                            rowCount--;
                            i--;
                        }
                    }

                } catch (e) {
                    alert(e);
                }
            }

            function GetAuthor(count) {
                //alert('aa');
                $.ajax({
                    type: "POST",
                    data: "{}",
                    url: "AuthorMaster.aspx/GetAuthorList",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d == "[]") {
                            jAlert("Please create Author Master first", "Message", function (r) {
                            });
                        }
                        else {
                            debugger;
                            $("#ddlAuthor_" + count + "").append("<option value='0'>--Select--</option>");
                            $.each(JSON.parse(msg.d), function (index, obj) {
                                $("#ddlAuthor_" + count + "").append("<option value='" + obj.Author + "'>" + obj.Author + "</option>");
                            });
                        }
                    },
                    error: function (msg) {
                    }
                });
            }

            function addTableRowCodeTable(jQtable, count) {
                debugger;
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                var count = table.rows.length+1;

                if (count > 5) {
                    jAlert("Maximum Four Authors are Aloowed", "Message", function (r) {
                    });
                    return false;
                }

                jQtable.each(function () {

                    debugger;
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = 3;

                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += createcheckBox(count, "_" + count);
                                GetAuthor(count);
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='center'>";
                                //tds += count;
                                tds += "<select type='select' name='Author' id='ddlAuthor_" + count + "' class='form-control input-sm'>";
                                tds += "</select>";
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


            function GetSelectedAuthors() {
                debugger;
             var table = document.getElementById('CodeTable');
             var count = table.rows.length
             var rows = $('#CodeTable tr:gt(0)');
             rows.each(function (index) {
                 debugger;
                 var Authors = "";
                 $(this).children("td").each(function () {
                     debugger;
                     if (this.childNodes.length > 0) {
                         debugger;
                         if (this.childNodes[0].type == "select-one") {
                             debugger;
                             if (this.childNodes[0].name == "Author") {
                                 debugger;
                                 Authors = this.childNodes[0].value;
                                 if (Authors == "0") {
                                     jAlert('Please Select Author', 'Warning Message', function (r) {
                                         this.childNodes[0].focus();
                                     });
                                     return;
                                 }
                                 else {
                                     if (AllAuthors == "") {
                                         AllAuthors = Authors;
                                     }
                                     else {
                                         AllAuthors += ","+Authors;
                                     }
                                 }
                             }
                         }
                     }
                 });
             });
         
            }


            function fnGetCreateTable(ListOfAuthors) {
                debugger;
                var List = ListOfAuthors.split(",");
                for (var i = 0; i < List.length; i++) {
                    addCodeTableWithValue("#CodeTable",List[i]);
                }
            }

            function addCodeTableWithValue(jQtable, value) {
                debugger;
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                var count = table.rows.length + 1;

                jQtable.each(function () {

                    debugger;
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = 3;

                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += createcheckBox(count, "_" + count);
                                GetAuthor(count);
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='center'>";
                                //tds += count;
                                tds += "<select type='select' name='Author' id='ddlAuthor_" + count + "' class='form-control input-sm'>";
                                tds += "<option value=" + value + ">" + value + "</option>";
                                tds += "</select>";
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






            function fnGetTitle() {
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{Title:'" + $('#txtbookcodename2')[0].value + "'}",
                    url: "LibraryRetrival.aspx/GetTitle",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $('#txtbookcodename2').autocomplete({
                            source: msg.d,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $('#txtbookcodename2')[0].value = LTrim(RTrim(loc_array[0]));
                                return false;
                            }
                        });

                    },
                    error: function () {
                        jAlert('Error Discription :' + msg.d, 'Error Message', function (e) {
                        });
                        return;
                    }
                });
            }


            function fnGetAccession() {
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{AccessionNo:'" + $('#txtSearchAcceession')[0].value + "'}",
                    url: "LibraryRetrival.aspx/BookDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $('#txtSearchAcceession').autocomplete({
                            source: msg.d,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $('#txtSearchAcceession')[0].value = LTrim(RTrim(loc_array[0]));
                                return false;
                            }

                        });
                    },
                    error: function (msg) {
                        jAlert('Error Discription :' + msg.d, 'Error Message', function (r) {

                        });
                        return;
                    }
                });
            }


            function fnClearNew() {
                $("#txtbookcodename2")[0].value = "YYY";
                $("#txtSearchAcceession")[0].value = "YYY";
                $("#ddlSearchDept").val("YYY");
                $("#ddlSearchPub").val("YYY");
            }

//===============================================================Author AutoTable=============================================================

           

    </script>

    <%--script end--%>

  
    <div class="RightColumn">
        <input type="hidden" id="hiddenAvailableonRack" enableviewstate="true" />
        <input type="hidden" id="hiddenID" enableviewstate="true" />
        <input type="hidden" id="hiddenAuthors" enableviewstate="true" />
<%--
          <input type="hidden" value="Library" class="pageHead"/>--%>
  <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> Book Master Entry </span>--%>
        
        <div class="header" style="color:White; font-family: Book Antiqua;padding-left:0px; ">
        <center>
        <table id="table3" >
            <tr>
                <td colspan="2" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;CREATE&nbsp;&nbsp;<input type="radio" value="2"
                            id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;VIEW
                </td>
            </tr>
        </table>
        </center>
        </div>
        

        <table class="data-table" id="table1" style="font-family:Book Antiqua">
            <tr>

            <td class="Label" align="left" style="padding-left:20px;">
                    Date:
                </td>
                <td align="left">
                    <input id="txtdate1" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"  placeholder="dd/mm/yyyy" />
                </td>

                <td class="Label" align="left" style="width: 40%; padding-left:20px;">
                    Accession No:&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="text" id="txtbookcode" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" disabled="disabled" value="LBM0000000" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="left" style="width: 40%; padding-left:20px;">
                    Book Title: <span style="color: Red; font-weight: bold;">*</span>
                </td>
                <td align="left">
                    <input type="text" id="txtbookname" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        style="width: 300px;" class="form-control input-sm" />
                </td>

                 <td class="Label" align="left" style="width: 40%;padding-left:20px;">
                    Author Name :<span style="color: Red; font-weight: bold;">*</span>
                </td>
                <%--<td align="left">
                    <select id="ddlAuthor" style="width: 200px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>--%>
<%--===================================================For Author AutoTable=============================================================================--%>
                <td class="" align="left">
                    <input id="plus" type="button" value="+ &nbsp;" onclick="addTableRowCodeTable('#CodeTable',1)"
                        style="height: 30px; width: 30px; text-align: center;" title='Add subject details'
                        onmouseover='this.tiltle' />
                    <input id="minus" type="button" value="- &nbsp;" onclick="deleteRowCodeTable('CodeTable',1)"
                        style="height: 30px; width: 30px; text-align: center;" title='Remove checked enter subject details'
                        onmouseover='this.tiltle' />

                        <br/>
                        <table class="data-table" id="CodeTable">
                        <tr style='display:none;'><td></td><td></td></tr>
                        </table>
                </td>
<%--===================================================For Author AutoTable=============================================================================--%>
            </tr>

            <tr>
            <td class="Label" align="left" style="width: 40%; padding-left:20px;">
                    Book Category:<span style="color: Red; font-weight: bold;">*</span>
                </td>
                <td align="left">
                    <select id="ddlcategory" style="width: 200px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                    </td> 
                    
                    
            <td class="Label" align="left" style="width: 40%;padding-left:20px;">
                    Book Type:<span style="color: Red; font-weight: bold;">*</span>
                </td>
                <td align="left">
                    <select id="ddlbooktype" style="width: 200px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                    </td>              
            </tr>

            <tr>

            <td class="Label" align="left" style="width: 40%; padding-left:20px;">
                    Publication: <span style="color: Red; font-weight: bold;">*</span>
                </td>
                <td align="left">
                    <select id="ddlpublication" style="width: 200px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                    </td> 


             <td class="Label" align="left" style="width:40%;padding-left:20px;">
                    Edition:&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="text" id="txtEDITION" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 300px;" class="form-control input-sm"/>
                </td>

               
            </tr>
            <tr>
                <td class="Label" align="left" style="width: 40%; padding-left:20px;">
                    Year of Publishing:&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="text" id="txtyear" onfocus="DoFocus(this);" onblur="DoBlur(this);" onkeydown="fnNumericvalidation(this);"
                        maxlength="4" class="form-control input-sm" />
                </td>

                 <td class="Label" align="left" style="width: 40%;padding-left:20px;">
                    Vol: <span style="color: Red; font-weight: bold;">*</span>
                </td>
                <td align="left">
                    <input type="text" id="txtvol" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        style="width: 300px;"  onkeydown="fnNumericvalidation(this);"
                       class="form-control input-sm"/>
                </td>

            </tr>

            <tr>
            
             <td class="Label" align="left" style="width: 40%; padding-left:20px;">
                    Page: <span style="color: Red; font-weight: bold;">*</span>
                </td>
                <td align="left">
                    <input type="text" id="txtpage" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        style="width: 300px;"  onkeydown="fnNumericvalidation(this);" class="form-control input-sm" />
                </td>

                 <td class="Label" align="left" style="width: 40%;padding-left:20px;">
                    Source: <span style="color: Red; font-weight: bold;">*</span>
                </td>
                <td align="left">
                    <input type="text" id="txtsource" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        style="width: 300px;" class="form-control input-sm" />
                </td>     
            </tr>

            <tr>
             <td class="Label" align="left" style="width: 40%; padding-left:20px;">
                    Status: <span style="color: Red; font-weight: bold;">*</span>
                    <br/>(G/D/L) 
                </td>
                <td align="left">
                  <%--  <input type="text" id="txtstatus" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        style="width: 300px;" class="form-control input-sm"/>--%>
                     <select id="txtstatus" style="width: 200px;" class="form-control input-sm">
                        <option value="0">Select</option>
                          <option value="GOOD">GOOD</option>
                          <option value="DAMAGED">DAMAGED</option>
                         <%-- <option value="LOST">LOST</option>--%>
                    </select>
                </td>
                 <td class="Label" align="left" style="width: 40%; padding-left:20px;">
                    <%--Department--%>Supplier: <span style="color: Red; font-weight: bold;">*</span>
                </td>
                <td align="left">
                    <select id="ddldepartment" style="width: 200px;" class="form-control input-sm">
                        <option value="0">Select</option>
                        
                    </select>
                    </td> 
                 <td class="Label" align="left" style="padding-left:20px;display:none;">
                   Date:
                </td>
                <td align="left" style="display:none">
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" placeholder="dd/mm/yyyy"  />
                </td>
               
            </tr>


            <tr style="display:none;">

           

                    <td class="Label" align="left" style="width: 40%;padding-left:20px;"">
                    B.Tech | M.Tech Book: <span style="color: Red; font-weight: bold;">*</span>
                </td>
                <td align="left">
                    <select id="ddlbmtech" style="width: 200px;" class="form-control input-sm">
                        <option value="0">Select</option>
                         <option value="1">B.Tech Book</option>
                          <option value="2">M.Tech Book</option>
                          <option value="3">MBA Book</option>
                    </select>
                    </td> 
               
            </tr>

            <tr>
            <td>
            <asp:CheckBox ID="chkusedbook" name="chkradio" Text=" Used Book" runat="server" value="1"/>
            </td><td></td><td class="Label" align="left" style="padding-left:20px;">
                   New Title:
                </td>
                <td align="left">
                    <input id="txtnewtitle" onfocus="DoFocus(this);"  class="form-control input-sm" />
                </td>
                
            </tr>

            <tr>
                <td class="Label" align="left" style="padding-left:20px;">
                    Price of Book: <span style="color: Red; font-weight: bold;">*</span>
                </td>
                <td align="left">
                    <input id="txtprice" onfocus="DoFocus(this);" onblur="onblurCalculation(this);" class="form-control input-sm"
                        onkeydown="fnNumericvalidation(this);" value="0.00" />
                </td>

                <td class="Label" align="left" style="padding-left:20px;">
                    Quantity: <span style="color: Red; font-weight: bold;">*</span>
                </td>
                <td align="left">
                    <input id="txtquantity" onfocus="DoFocus(this);" onblur="onblurCalculation(this);"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="000" />
                </td>

            </tr>

            <tr>
             <td class="Label" align="left" style="padding-left:20px;">
                    GST%:
                </td>
                <td align="left">
                    <input id="TexGST" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"   onkeydown="fnNumericvalidation(this);" value="0"/>
                </td>

                <td class="Label" align="left" style="padding-left:20px;">
                    Total:
                </td>
                <td align="left" class="Label" id="tdtotal">
                </td>
            </tr>

            <tr>
            <td class="Label" align="left" style="padding-left:20px;">
                    Bill No:&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtbillno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="" />
                </td>

                <td class="Label" align="left" style="padding-left:20px;">
                  Bill Date:
                </td>
                <td align="left">
                    <input id="txtdate3" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" placeholder="dd/mm/yyyy"/>
                </td>
            </tr>     


                 <tr>
                 <td class="Label" align="left" style="padding-left:20px;">
                    Rack No/Name:<span style="color: Red; font-weight: bold;">*</span>
                </td>
                <td align="left">
                        <select id='txtracknumber' class="form-control input-sm" style="width:200px;" onchange="fnCheckRackSpace();">
                        <option>Select</option>
                        </select>
                </td> 
                <td class="Label" align="left" style="padding-left:20px;">
                    ISBN:&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtISBN" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="" />
                </td>
                </tr>
            
            <tr id="trbutton">
                <td colspan="4" align="center">
                    <input type="button" id="btnsubmit" class="btn btn-primary" value="Submit" onclick="fninsertBookDetails();" />&nbsp;&nbsp;<input
                        type="button" id="btnclear" class="btn btn-secondary" value="Clear" onclick="OnRadioClick('rbtnew');" />&nbsp;&nbsp;<input
                            type="button" id="btnexit" class="btn btn-danger" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>

      <%--  //Uodationm--%>
        <table class="data-table" id="table2" style="display: none; font-family:Book Antiqua">
            <tr>
                <td style="text-align: right;">
                    Enter Book Title
                </td>
                <td align="left">
                    <input type="text" id="txtbookcodename" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        style="display: none;" class="form-control input-sm" />
                    <input type="text" id="txtbookcodename2"  value='YYY'
                        class="form-control input-sm"  />
                </td>
                <td id="tdbookTitle" class="Label" style='display: none;'>
                </td>
                <td>
                    Acceesion No
                </td>
                <td>
                    <input type="text" id="txtSearchAcceession" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" value='YYY' />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Department
                </td>
                <td>
                    <select id="ddlSearchDept" class="form-control input-sm">
                        <option value="YYY">YYY</option>
                    </select>
                </td>
                <td style="text-align: right; display: none;">
                </td>
                <td style="text-align: right;">
                    Publication
                </td>
                <td>
                    <select id="ddlSearchPub" class="form-control input-sm">
                        <option value="YYY">YYY</option>
                    </select>
                </td>
            </tr>
            <tr>
            <td colspan='5' align="center">
            <input type="button" id="btnNewSearch" class="btn btn-primary" value="SEARCH" onclick="getAllBooks();" />&nbsp;&nbsp;
            <input type="button" id="btnclear" class="btn btn-primary" value="CLEAR" onclick="location.reload();<%--fnClearNew();--%>" />&nbsp;&nbsp;
            </td>
            </tr>
        </table>
       
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;font-weight:bold; font-family:Book Antiqua:">
           <tr style="color:Blue;">
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 20%;">
                    Book Title
                </td>
                <td style="width: 20%;">
                    Author Name
                </td>
                <td style="width: 20%;">
                    Category
                </td>
                <td style="width: 20%;">
                    Publication Name
                </td>
                <td style="width: 20%;">
                    Accession No
                </td>
               <%-- <td style="width: 5%;">
                </td>--%>
            </tr>
        </table>
    </div>
    <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: #000000;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: transparent" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
    </div>
</asp:Content>
