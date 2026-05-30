<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="workingdaymaster.aspx.cs" Inherits="Master_workingdaymaster" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <style>
            .dropdown1 {
                position: relative;
                width: 200px;
            }

            .dropdown-btn1 {
                padding: 10px;
                border: 1px solid #ccc;
                cursor: pointer;
                background: #ffffff4a;
            }

            .dropdown-content1 {
                display: none;
                position: absolute;
                width: 100%;
                border: 1px solid #ccc;
                background: #fff;
            }

            .dropdown-content1 div {
                padding: 10px;
                cursor: pointer;
                /* display: flex;*/
                align-items: center;
            }

            .dropdown-content1 div:hover {
                background: #f1f1f1;
            }

            .dropdown-content1 img {
                width: 90px;
            }




            body {
                margin: 0;
                font-family: 'Verdana', sans-serif;
                background-color: #f4f4f4;
                /* Light background for better contrast */
            }

            #Examwait {
                position: fixed;
                top: 50%;
                left: 50%;
                transform: translate(-50%, -50%);
                display: none;
                /* Initially hidden */
                z-index: 1000;
                /* Ensure it’s on top of other content */
            }


            #Examwait1 {
                position: fixed;
                top: 50%;
                left: 50%;
                transform: translate(-50%, -50%);
                display: none;
                /* Initially hidden */
                z-index: 1000;
                /* Ensure it’s on top of other content */
            }

            .modal-content {
                text-align: center;
                width: 300px;
                height: 160px;
                font-family: 'Verdana', sans-serif;
                color: #ffffff;
                background: linear-gradient(135deg, #4A90E2, #50E3C2);
                border-radius: 15px;
                padding: 20px;
                box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
                position: relative;
                animation: fadeIn 0.5s ease-in-out;
            }

            .loader-container {
                display: flex;
                align-items: center;
                justify-content: center;
                height: 100%;
                width: 100%;
                position: absolute;
                top: 0;
                left: 0;
                z-index: 0;
            }

            #signatureCanvas {
                border: 1px solid #000;
                background-color: white;
            }

            .loader {
                border: 8px solid rgba(255, 255, 255, 0.2);
                border-left: 8px solid #ffffff;
                border-radius: 50%;
                width: 125px;
                height: 125px;
                animation: spin 1s linear infinite;
                position: relative;
            }

            .modal-content1 {
                display: flex;
                flex-direction: column;
                width: 700px;
                height: 450px;
                font-family: 'Outfit', 'Segoe UI', sans-serif;
                color: #ffffff;
                background: rgba(45, 52, 54, 0.95);
                backdrop-filter: blur(15px);
                border-radius: 24px;
                padding: 0;
                box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.5);
                position: relative;
                animation: modalSlideUp 0.4s cubic-bezier(0.16, 1, 0.3, 1);
                border: 1px solid rgba(255, 255, 255, 0.1);
                overflow: hidden;
            }

            @keyframes modalSlideUp {
                from {
                    opacity: 0;
                    transform: translateY(20px);
                }

                to {
                    opacity: 1;
                    transform: translateY(0);
                }
            }

            .modal-header {
                display: flex;
                justify-content: space-between;
                align-items: center;
                padding: 20px 30px;
                background: rgba(255, 255, 255, 0.05);
                border-bottom: 1px solid rgba(255, 255, 255, 0.1);
            }

            .modal-header h2 {
                margin: 0;
                font-size: 1.5rem;
                font-weight: 600;
                background: linear-gradient(to right, #fff, #a29bfe);
                -webkit-background-clip: text;
                background-clip: text;
                -webkit-text-fill-color: transparent;
            }

            .close-modal {
                background: rgba(255, 255, 255, 0.1);
                border: none;
                color: #fff;
                width: 32px;
                height: 32px;
                border-radius: 50%;
                cursor: pointer;
                display: flex;
                align-items: center;
                justify-content: center;
                transition: all 0.3s ease;
            }

            .close-modal:hover {
                background: #ff7675;
                transform: rotate(90deg);
            }

            .modal-body-flex {
                display: flex;
                flex: 1;
                overflow: hidden;
            }

            .modal-left {
                flex: 1;
                padding: 30px;
                display: flex;
                flex-direction: column;
                gap: 20px;
                border-right: 1px solid rgba(255, 255, 255, 0.1);
            }

            .modal-right {
                flex: 1.2;
                padding: 30px;
                display: flex;
                flex-direction: column;
                align-items: center;
                justify-content: center;
                background: rgba(0, 0, 0, 0.2);
            }

            .dropdown1 {
                position: relative;
                width: 100%;
            }

            .dropdown-btn1 {
                padding: 15px 20px;
                border: 2px solid rgba(255, 255, 255, 0.1);
                border-radius: 12px;
                cursor: pointer;
                background: rgba(255, 255, 255, 0.05);
                color: #fff;
                display: flex;
                justify-content: space-between;
                align-items: center;
                transition: all 0.3s ease;
            }

            .dropdown-btn1:hover {
                border-color: #6c5ce7;
                background: rgba(108, 92, 231, 0.1);
            }

            .dropdown-content1 {
                display: none;
                position: absolute;
                top: calc(100% + 10px);
                width: 100%;
                border: 1px solid rgba(255, 255, 255, 0.1);
                background: #2d3436;
                border-radius: 12px;
                box-shadow: 0 10px 25px rgba(0, 0, 0, 0.3);
                z-index: 100;
                max-height: 250px;
                overflow-y: auto;
            }

            .dropdown-content1 div {
                padding: 12px 20px;
                cursor: pointer;
                display: flex;
                align-items: center;
                gap: 15px;
                transition: all 0.2s ease;
            }

            .dropdown-content1 div:hover {
                background: rgba(108, 92, 231, 0.2);
                padding-left: 25px;
            }

            .dropdown-content1 div.selected-layout {
                background: rgba(108, 92, 231, 0.4);
                border-left: 4px solid #6c5ce7;
            }

            .preview-actions {
                display: none;
                justify-content: center;
                gap: 15px;
                margin-top: 15px;
                width: 100%;
            }

            .prem-btn {
                padding: 10px 20px;
                border: none;
                border-radius: 8px;
                font-size: 14px;
                font-weight: 500;
                cursor: pointer;
                display: flex;
                align-items: center;
                gap: 8px;
                transition: all 0.3s ease;
                color: #fff;
            }

            .edit-prem {
                background: #55efc4;
                color: #2d3436;
            }

            .delete-prem {
                background: #ff7675;
            }

            .edit-prem:hover {
                background: #00b894;
                transform: translateY(-2px);
                box-shadow: 0 4px 12px rgba(85, 239, 196, 0.4);
            }

            .delete-prem:hover {
                background: #d63031;
                transform: translateY(-2px);
                box-shadow: 0 4px 12px rgba(255, 118, 117, 0.4);
            }

            .edit-form-container {
                display: none;
                flex-direction: column;
                gap: 12px;
                padding: 15px;
                background: rgba(255, 255, 255, 0.05);
                border-radius: 12px;
                margin-top: 15px;
                border: 1px solid rgba(255, 255, 255, 0.1);
                width: 100%;
                box-sizing: border-box;
            }

            .edit-form-row {
                display: flex;
                align-items: center;
                gap: 10px;
                justify-content: space-between;
            }

            .edit-form-row label {
                font-size: 13px;
                color: #a29bfe;
                font-weight: 500;
            }

            .edit-input {
                width: 80px;
                padding: 8px 12px;
                background: rgba(0, 0, 0, 0.3);
                border: 1px solid rgba(255, 255, 255, 0.1);
                border-radius: 6px;
                color: #fff;
                font-size: 14px;
                outline: none;
                transition: border-color 0.3s;
            }

            .edit-input:focus {
                border-color: #6c5ce7;
            }

            .form-actions {
                display: flex;
                gap: 10px;
                margin-top: 5px;
            }

            .save-btn {
                background: #55efc4;
                color: #2d3436;
                flex: 1;
                height: 38px;
            }

            .cancel-btn {
                background: rgba(255, 255, 255, 0.1);
                flex: 1;
                height: 38px;
            }

            .save-btn:hover {
                background: #00b894;
                transform: scale(1.02);
            }

            .cancel-btn:hover {
                background: rgba(255, 255, 255, 0.2);
                transform: scale(1.02);
            }

            .disabled-section {
                opacity: 0.4 !important;
                pointer-events: none !important;
                filter: grayscale(1);
                transition: all 0.3s ease;
            }

            .upload-section {
                margin-top: auto;
                text-align: center;
            }

            .upload-btn {
                background: linear-gradient(135deg, #6c5ce7, #a29bfe);
                color: white;
                padding: 12px 24px;
                border-radius: 12px;
                border: none;
                cursor: pointer;
                font-weight: 600;
                transition: all 0.3s ease;
                width: 100%;
                display: flex;
                align-items: center;
                justify-content: center;
                gap: 10px;
            }

            .upload-btn:hover {
                transform: translateY(-2px);
                box-shadow: 0 5px 15px rgba(108, 92, 231, 0.4);
            }

            .preview-container {
                width: 100%;
                height: 100%;
                display: flex;
                flex-direction: column;
                align-items: center;
                gap: 15px;
            }

            .preview-box {
                width: 100%;
                flex: 1;
                border: 2px dashed rgba(255, 255, 255, 0.2);
                border-radius: 16px;
                display: flex;
                align-items: center;
                justify-content: center;
                overflow: hidden;
                position: relative;
                background: rgba(0, 0, 0, 0.3);
                padding: 10px;
            }

            #sideImagePreview {
                max-width: 100%;
                max-height: 100%;
                object-fit: contain;
                border-radius: 4px;
                transition: transform 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275);
                display: block;
                margin: auto;
            }

            .preview-label {
                font-size: 0.9rem;
                color: rgba(255, 255, 255, 0.5);
                font-weight: 500;
            }

            #layoutUploadStatus {
                font-size: 0.8rem;
                color: #55efc4;
                margin-top: 10px;
                height: 15px;
            }

            .inner-circle {
                position: absolute;
                top: 50%;
                left: 50%;
                transform: translate(-50%, -50%);
                width: 20px;
                height: 20px;
                background-color: #ffffff;
                border-radius: 50%;
            }

            #textexam {
                font-size: 35px;
                color: #ffffff;
                position: relative;
                z-index: 1;
                margin-top: 32px;
            }

            @keyframes spin {
                0% {
                    transform: rotate(0deg);
                }

                100% {
                    transform: rotate(360deg);
                }
            }

            @keyframes fadeIn {
                from {
                    opacity: 0;
                }

                to {
                    opacity: 1;
                }
            }
        </style>
        <script type="text/javascript">
            $(document).ready(function () {
                $('#Button1').hide();
                $('#displinemaster').hide();
                $('#teacher_reamrkmaster').hide();
                $('#examheadermaster').hide();
                $('#testheadertransfer').hide();
                $('#trsubmit').hide();
                $('#trsingteacher').hide();

                /// $('#wait').show();
                //dummy_data();
                ///$('#tbl_select_month_count').hide();
                $('#select_month_count').hide();
                $('#headernameofresult').hide();
                $('#logo_header').hide();
                $('#tbl_stnd').hide();
                $('#singdata').hide();
                $('#exammaster').hide();

                $('#ddlbatch').focus();
                debugger;
                fngetbatchcode_();
                //            fngetbatchcode("2");
                debugger;

                $('#btnupdate').hide();

                //            $('#CodeTable').hide();
                $('#Select1').bind('change', function () {
                    if ($(this).val() != "0") {

                        fnget_subject($('#Select1 option:selected').text());

                    }

                });

                $('#ddlSingteacher').bind('change', function () {
                    $('#singdata').empty();
                    if ($(this).val() != "0") {

                        fnGetImage();
                    }
                });

                $('#ddl_class_exammaster').bind('change', function () {
                    if ($(this).val() != "0") {
                        debugger;

                        fngettestheader($('#ddl_class_exammaster option:selected').text());



                    }

                });
                $('#ddlbatch').bind('change', function () {
                    if ($(this).val() != "0") {
                        fnget_signature();
                        fngetStandard($('#ddlbatch option:selected').text());

                    }

                });
                $('#ddl_class').bind('change', function () {
                    if ($(this).val() != "0") {

                        fnget_subject_garde($('#ddl_class option:selected').text());

                    }

                });

                //            jQuery(document).on('change', '[id*="fieldname1_"]', function () {
                ////                var v = new String(this.value);
                ////                if (/^[a-x0-9]{3}[\-\.]?[a-x0-9]{3}[\-\.]?[a-x0-9]{3}$/i.test(v)) {
                ////                    this.value = v.replace(/^([a-x0-9]{3})[\-\.]?([a-x0-9]{3})[\-\.]?([a-x0-9]{3})$/i, "$1-$2-$3");
                ////                }
                //            });

                $('#adhar').bind('keyup keydown', function () {
                    debugger;
                    $(this).val(function (index, value) {
                        return value.replace(/[^a-z0-9]+/gi, '').replace(/(.{4})/g, '$1 ');
                    });
                    $('#adhar').on('copy cut paste', function () {
                        setTimeout(function () {
                            $('#adhar').trigger("change");
                        });
                    });


                    //                debugger;
                    //                var v = new String(this.value);
                    //                if (/^[a-x0-9]{3}[\-\.]?[a-x0-9]{3}[\-\.]?[a-x0-9]{3}$/i.test(v)) {
                    //                    this.value = v.replace(/^([a-x0-9]{3})[\-\.]?([a-x0-9]{3})[\-\.]?([a-x0-9]{3})$/i, "$1-$2-$3");
                    //                }

                });

                //            $('#autocompleteTable').on('keyup', 'input', function (e) {
                //                debugger;
                //                var key = e.which;
                //                var id = e.target.id;
                //                var splitValue = id.split('_');
                //                if (key == 13) {
                //                    var days = "";
                //                    //                    id = '#' + id + '';
                //                    //days = $('#' + id + '')[0].value;
                //                    days = $(id)[0].value;
                //                   
                //                    fnisertdata(days, splitValue[1]);
                //                  

                //                    // id = '#text_' + monthnumber + '';

                //                }


                //            });
                $('#autocompleteTable').on('keyup', 'input', function (e) {
                    debugger;
                    var key = e.which;
                    var id = e.target.id;
                    var splitValue = id.split('_');
                    if (key == 13) {
                        var days = "";

                        days = $('#' + e.target.id + '')[0].value;

                        fnisertdata(days, splitValue[1], id);




                    }


                });

                $('#tbl_month').on('keyup', 'input', function (e) {
                    debugger;
                    var key = e.which;
                    var id = e.target.id;
                    var splitValue = id.split('_');
                    if (key == 13) {
                        var sqnce = "";

                        month_sq = $('#' + e.target.id + '')[0].value;

                        fnisertdata_monthmaster(month_sq, splitValue[1]);




                    }


                });

                $('#tblheadernameofresult').on('keyup', 'input', function (e) {
                    debugger;
                    var key = e.which;
                    var id = e.target.id;
                    var splitValue = id.split('_');
                    if (key == 13) {
                        var exam_name = "";

                        exam_name = $('#' + e.target.id + '')[0].value;

                        fnisertdata_exam_name(exam_name, splitValue[1]);
                        //   fngetexamnamedata();



                    }


                });






                function pressfloat(value) {
                    const floatValue = parseFloat(value);
                    return isNaN(floatValue) ? 0 : floatValue;
                }

                $('#tbl_select_month_count').on('keyup', 'input', function (e) {
                    debugger;
                    var key = e.which;
                    var id = e.target.id;
                    var splitValue = id.split('_');
                    if (splitValue[0] == 'examnamemonth') {
                        if ($('#' + e.target.id + '')[0].value == "")
                            $('#' + e.target.id + '').val('0')

                        if ($('#' + e.target.id + '')[0].value == "0")
                            $('#stmonth_' + splitValue[1]).val('0');
                        else
                            $('#stmonth_' + splitValue[1]).val('1');

                        $('#endmonth_' + splitValue[1]).val($('#' + e.target.id + '')[0].value);
                    }

                    if (splitValue[0] == 'stmonth') {
                        const examNameValue = $('#examnamemonth_' + splitValue[1]).val();
                        const stMonthValue = $('#stmonth_' + splitValue[1]).val();
                        if (pressfloat(examNameValue) == 0) {
                            $('#stmonth_' + splitValue[1]).val('0');
                            $('#endmonth_' + splitValue[1]).val('0');
                            jAlert('Plese Enter Display Month Count', 'Information Message', function (r) { $('#examnamemonth_' + splitValue[1]).focus(); });
                            return;
                        }


                        if ((pressfloat(examNameValue) + pressfloat(stMonthValue) - 1) > 12) {
                            $('#stmonth_' + splitValue[1]).val('1');
                            stMonthValue = '1';
                        }

                        const combinedValue = pressfloat(examNameValue) + pressfloat(stMonthValue) - 1;
                        $('#endmonth_' + splitValue[1]).val(combinedValue);
                    }

                    if (key == 13) {
                        var month_count = "";
                        var munths = "";

                        month_count = $('#examnamemonth_' + splitValue[1]).val();
                        munths = $('#stmonth_' + splitValue[1]).val() + '-' + $('#endmonth_' + splitValue[1]).val();
                        fnisertdata_month_count(month_count, splitValue[1], munths);




                    }


                });
                $('#tbl_exam_master').on('keyup', 'input', function (e) {
                    debugger;
                    var key = e.which;
                    var id = e.target.id;
                    var splitValue = id.split('_');
                    if (key == 13) {
                        var exam_name = "";

                        exam_name = $('#' + e.target.id + '')[0].value;

                        fnisertdata_exammaster(exam_name, splitValue[1]);




                    }


                });





            });
            function fnGetImage() {
                debugger;
                if ($('#ddlbatch option:selected').text() == 'Select') {
                    jAlert('Plese Select Section ', 'Information Message', function (r) { $('#ddlbatch').focus(); });
                    return;
                }
                if ($('#ddlSingteacher option:selected').text() == 'SELECT') {
                    jAlert('Plese Select Signature', 'Information Message', function (r) { $('#ddlSingteacher').focus(); });
                    return;
                }

                $('#singdata').hide();
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/GetImage",
                    data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "',classa:'" + $('#ddlclass option:selected').text() + "',SingteacherId:'" + $('#ddlSingteacher option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger
                        if (msg.d != null) {
                            $('#singdata').empty();
                            $('#singdata').show();
                            $('#singdata').append(msg.d);
                        }


                    },
                    error: function (msg) {


                    }





                });

            }

            function fngetbatchcode_() {

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/GetBatchcodemaster_forworkingday",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {

                        $('#ddlbatch').children('option').remove();
                        // $("#ddlbatch").append('<option value="0">Select</option>');
                        $("#ddlbatch").append('<option value="1">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                        }


                    },
                    error: function (msg) {


                    }

                });

            }


            //image
            function fnCompressImage(na) {
                debugger;
                var avni = na.id.split('_');
                const file = document.getElementById(avni[1]).files[0];
                if (!file) {
                    alert("Please select an image.");
                    return;
                }

                if ((file.size / 1024) <= 10) {
                    const reader = new FileReader();
                    reader.onload = function (e) {
                        uploadToServer(e.target.result, avni[2]);
                    };
                    reader.readAsDataURL(file);
                } else {
                    compressImage(file, function (dataUrl) {
                        uploadToServer(dataUrl, avni[2]);
                    });
                }
            }


            function compressImage(file, callback) {
                debugger;
                const reader = new FileReader();
                reader.onload = function (e) {
                    debugger;
                    const img = new Image();
                    img.onload = function () {
                        const canvas = document.createElement('canvas');
                        canvas.width = img.width;
                        canvas.height = img.height;
                        const ctx = canvas.getContext('2d');
                        ctx.fillStyle = "white";
                        ctx.fillStyle = "background:none;";
                        ctx.fillRect(0, 0, canvas.width, canvas.height);
                        ctx.drawImage(img, 0, 0);
                        applySignatureFilter(ctx, canvas);
                        let quality = 0.9;
                        let dataUrl = canvas.toDataURL('image/jpeg', quality);

                        while ((dataUrl.length * 0.75) / 1024 > 10 && quality > 0.05) {
                            debugger;
                            quality -= 0.05;
                            dataUrl = canvas.toDataURL('image/jpeg', quality);
                        }

                        callback(dataUrl);
                    };
                    img.src = e.target.result;
                };
                reader.readAsDataURL(file);
            }



            function uploadToServer(base64Image, id) {
                debugger;
                var divisionSTD = id.split('XX');
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/SaveImage",
                    //  data: JSON.stringify({ imageData: base64Image, std: $('#ddlclass option: selected').text(), SingteacherId: $('#ddlSingteacher option: selected').text(), division=division[1] }),
                    data: "{imageData:'" + base64Image + "',std:'" + divisionSTD[2] + "',SingteacherId:'" + $('#ddlSingteacher option:selected').val() + "',division:'" + divisionSTD[1] + "',batchcode:'" + $('#ddlbatch option:selected').text() + "' }",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        debugger;
                        if (response.d != null) {
                            const container = document.getElementById(id);
                            const img = document.createElement('img');
                            img.style.width = '158px';
                            img.style.height = '71px';
                            img.src = response.d;
                            $('#' + id).empty();
                            container.appendChild(img);
                            if (divisionSTD[2] == 'All') {
                                fnGetImage();
                            }
                        } else {
                            jAlert('Please Select Image jpeg.', 'Alert');
                        }

                    },
                    error: function () {
                        jAlert('Please Select Image jpeg.', 'Information Message');
                    }
                });
            }

            function applySignatureFilter(ctx, canvas) {
                debugger;
                let imageData = ctx.getImageData(0, 0, canvas.width, canvas.height);
                let data = imageData.data;

                for (let i = 0; i < data.length; i += 4) {
                    let r = data[i], g = data[i + 1], b = data[i + 2];
                    let brightness = 0.299 * r + 0.587 * g + 0.114 * b;

                    if (brightness > 200) {
                        data[i] = data[i + 1] = data[i + 2] = 255;
                    } else {
                        data[i] = data[i + 1] = data[i + 2] = 0;
                    }
                }

                ctx.putImageData(imageData, 0, 0);
            }
            //endImage
            function OnRadioClick(ratio) {
                debugger;
                $('#trsubmit').hide();
                $('#trsingteacher').hide();
                $('#singdata').hide();
                if (ratio.value == "2") {



                    debugger;

                    fngetmonthcountdata();
                    fngetexamnamedata();
                    debugger;
                    fnget_logo_header();

                    $('#testheadertransfer').hide();
                    $('#examheadermaster').hide();
                    $('#tbl_month').hide();
                    $('#bottam_signature').hide();
                    $('#workingday').hide();
                    $('#select_month_count').show();
                    $('#tbl_select_month_count').show();

                    $('#headernameofresult').show();
                    $('#logo_header').show();
                    $('#exammaster').hide();
                    $('#Button1').hide();
                    $('#suject_list').hide();
                    $('#div_forgrade').hide();

                    $('#test_namemaster').hide();

                    $('#tbl_stnd').hide();
                    $('#displinemaster').hide();
                    $('#teacher_reamrkmaster').hide();

                }
                else if (ratio.value == "3") {


                    debugger;

                    fngetexammaster();
                    fnget_standard_for_exammaster();
                    fnget_standard_for_testheader();
                    fnget_standard_for_nontestheader();
                    /// fngettestheader();
                    $('#testheadertransfer').show();
                    $('#examheadermaster').show();
                    $('#suject_list').hide();
                    $('#tbl_month').hide();
                    $('#bottam_signature').hide();
                    $('#exammaster').hide();
                    $('#test_namemaster').hide();
                    $('#workingday').hide();
                    $('#select_month_count').hide();
                    $('#tbl_select_month_count').hide();

                    $('#headernameofresult').hide();
                    $('#logo_header').hide();
                    $('#workingday').hide();
                    $('#Button1').hide();
                    $('#div_forgrade').hide();
                    $('#tbl_stnd').hide();
                    $('#displinemaster').hide();
                    $('#teacher_reamrkmaster').hide();

                }
                else if (ratio.value == "10") {


                    debugger;

                    fngetexammaster();
                    fnget_standard_for_exammaster();
                    fnget_standard_for_testheader();
                    fnget_standard_for_nontestheader();
                    $("#test_namemaster").hide();
                    /// fngettestheader();
                    $('#exammaster').show();
                    $('#testheadertransfer').hide();
                    $('#examheadermaster').hide();

                    $('#suject_list').hide();
                    $('#tbl_month').hide();
                    $('#bottam_signature').hide();


                    $('#workingday').hide();
                    $('#select_month_count').hide();
                    $('#tbl_select_month_count').hide();

                    $('#headernameofresult').hide();
                    $('#logo_header').hide();
                    $('#workingday').hide();
                    $('#Button1').hide();
                    $('#div_forgrade').hide();
                    $('#tbl_stnd').hide();
                    $('#displinemaster').hide();
                    $('#teacher_reamrkmaster').hide();

                }
                else if (ratio.value == "4") {


                    debugger;

                    fngetsignature_header();

                    $('#testheadertransfer').hide();
                    $('#examheadermaster').hide();
                    $('#suject_list').hide();
                    $('#tbl_month').hide();
                    $('#bottam_signature').show();
                    $('#exammaster').hide();
                    $('#workingday').hide();
                    $('#select_month_count').hide();
                    $('#tbl_select_month_count').hide();

                    $('#headernameofresult').hide();
                    $('#logo_header').hide();
                    $('#workingday').hide();
                    $('#tbl_standard_sqnc').hide();
                    $('#Button1').hide();
                    $('#div_forgrade').hide();
                    $('#tbl_stnd').hide();
                    $('#test_namemaster').hide();
                    $('#displinemaster').hide();
                    $('#teacher_reamrkmaster').hide();
                }
                else if (ratio.value == "5") {


                    debugger;
                    fngetmonth_master();
                    jConfirm('Put Squence no, then press enter key for save data', 'Alert', function (r) { });
                    $('#testheadertransfer').hide();
                    $('#examheadermaster').hide();
                    $('#suject_list').hide();
                    $('#tbl_standard_sqnc').hide();
                    $('#tbl_month').show();
                    $('#bottam_signature').hide();
                    $('#exammaster').hide();
                    $('#workingday').hide();
                    $('#select_month_count').hide();

                    $('#tbl_select_month_count').hide();

                    $('#headernameofresult').hide();
                    $('#logo_header').hide();
                    $('#workingday').hide();
                    $('#Button1').hide();
                    $('#div_forgrade').hide();
                    $('#tbl_stnd').hide();
                    $('#test_namemaster').hide();
                    $('#displinemaster').hide();
                    $('#teacher_reamrkmaster').hide();
                }
                else if (ratio.value == "6") {


                    debugger;
                    fngestandardseqnce();

                    $('#testheadertransfer').hide();
                    $('#examheadermaster').hide();
                    $('#suject_list').hide();
                    $('#tbl_standard_sqnc').show();
                    $('#tbl_month').hide();
                    $('#bottam_signature').hide();
                    $('#exammaster').hide();
                    $('#workingday').hide();
                    $('#select_month_count').hide();
                    $('#tbl_select_month_count').hide();

                    $('#headernameofresult').hide();
                    $('#logo_header').hide();
                    $('#workingday').hide();
                    $('#Button1').show();
                    $('#div_forgrade').hide();
                    $('#tbl_stnd').hide();
                    $('#test_namemaster').hide();
                    $('#displinemaster').hide();
                    $('#teacher_reamrkmaster').hide();
                }
                else if (ratio.value == "7") {


                    debugger;
                    fnget_standard_for_subject_group();

                    $('#testheadertransfer').hide();
                    $('#examheadermaster').hide();
                    $('#tbl_stnd').show();
                    $('#suject_list').show();
                    $('#tbl_standard_sqnc').hide();
                    $('#tbl_month').hide();
                    $('#bottam_signature').hide();
                    $('#exammaster').hide();
                    $('#workingday').hide();
                    $('#select_month_count').hide();
                    $('#tbl_select_month_count').hide();
                    $('#tbl_standard_sqnc').hide();
                    $('#headernameofresult').hide();
                    $('#logo_header').hide();
                    $('#workingday').hide();
                    $('#div_forgrade').hide();
                    $('#Button1').hide();
                    $('#test_namemaster').hide();
                    $('#displinemaster').hide();
                    $('#teacher_reamrkmaster').hide();
                }
                else if (ratio.value == "8") {


                    debugger;


                    fnget_standard_for_subject_grade();
                    $('#testheadertransfer').hide();
                    $('#examheadermaster').hide();
                    $('#div_forgrade').show();
                    $('#suject_list_grade').show();
                    $('#tbl_stnd').hide();
                    $('#suject_list').hide();
                    $('#tbl_standard_sqnc').hide();
                    $('#tbl_month').hide();
                    $('#bottam_signature').hide();
                    $('#exammaster').hide();
                    $('#workingday').hide();
                    $('#select_month_count').hide();
                    $('#tbl_select_month_count').hide();
                    $('#tbl_standard_sqnc').hide();
                    $('#headernameofresult').hide();
                    $('#logo_header').hide();
                    $('#workingday').hide();
                    $('#Button1').hide();
                    $('#test_namemaster').hide();
                    $('#displinemaster').hide();
                    $('#teacher_reamrkmaster').hide();

                }
                else if (ratio.value == "9") {


                    debugger;
                    ////fnget_standard_for_subject_grade();
                    getdata();

                    getdisplinemasterdata();
                    $('#testheadertransfer').hide();
                    $('#examheadermaster').hide();
                    $('#div_forgrade').hide();
                    $('#suject_list_grade').hide();
                    $('#tbl_stnd').hide();
                    $('#suject_list').hide();
                    $('#tbl_standard_sqnc').hide();
                    $('#tbl_month').hide();
                    $('#bottam_signature').hide();
                    $('#exammaster').hide();
                    $('#workingday').hide();
                    $('#select_month_count').hide();
                    $('#tbl_select_month_count').hide();
                    $('#tbl_standard_sqnc').hide();
                    $('#headernameofresult').hide();
                    $('#logo_header').hide();
                    $('#workingday').hide();
                    $('#Button1').hide();
                    $('#test_namemaster').hide();
                    $('#teacher_reamrkmaster').hide();

                }
                else if (ratio.value == "10") {


                    debugger;
                    ////fnget_standard_for_subject_grade();
                    getdata_teacher_remark();

                    // getdisplinemasterdata();
                    $('#testheadertransfer').hide();
                    $('#examheadermaster').hide();
                    $('#div_forgrade').hide();
                    $('#suject_list_grade').hide();
                    $('#tbl_stnd').hide();
                    $('#suject_list').hide();
                    $('#tbl_standard_sqnc').hide();
                    $('#tbl_month').hide();
                    $('#bottam_signature').hide();
                    $('#exammaster').hide();
                    $('#workingday').hide();
                    $('#select_month_count').hide();
                    $('#tbl_select_month_count').hide();
                    $('#tbl_standard_sqnc').hide();
                    $('#headernameofresult').hide();
                    $('#logo_header').hide();
                    $('#workingday').hide();
                    $('#Button1').hide();
                    $('#test_namemaster').hide();
                    $('#displinemaster').hide();
                }
                else if (ratio.value == "19") {

                    debugger;

                    $('#testheadertransfer').hide();
                    $('#examheadermaster').hide();
                    $('#workingday').show();
                    $('#trsubmit').show();
                    $('#trsingteacher').show();
                    $('#autocompleteTable').hide();
                    $('#tbl_month').hide();
                    $('#bottam_signature').hide();
                    $('#select_month_count').hide();
                    $('#headernameofresult').hide();
                    $('#logo_header').hide();
                    $('#exammaster').hide();
                    $('#tbl_standard_sqnc').hide();
                    $('#Button1').hide();
                    $('#div_forgrade').hide();
                    $('#tbl_stnd').hide();
                    $('#test_namemaster').hide();
                    $('#displinemaster').hide();
                }
                else {
                    debugger;
                    $('#testheadertransfer').hide();
                    $('#examheadermaster').hide();
                    $('#workingday').show();
                    $('#tbl_month').hide();
                    $('#bottam_signature').hide();
                    $('#select_month_count').hide();
                    $('#headernameofresult').hide();
                    $('#logo_header').hide();
                    $('#exammaster').hide();
                    $('#tbl_standard_sqnc').hide();
                    $('#Button1').hide();
                    $('#div_forgrade').hide();
                    $('#tbl_stnd').hide();
                    $('#test_namemaster').hide();
                    $('#displinemaster').hide();
                }
            }

            function fntrnasfertestheader() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fntrnasfertestheader",
                    data: "{stdtestheader:'" + $('#ddl_class_testheader option:selected').text() + "',stdtestnonheader:'" + $('#ddl_class_non_testheader option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        jAlert('' + msg.d[0].Name + '', 'Information Message');



                    },
                    error: function (msg) {


                    }

                });
                fnget_standard_for_testheader();
                fnget_standard_for_nontestheader();
            }
            function getdata_teacher_remark() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/getdata_teacher_remark",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {



                        $("#teacher_reamrkmaster").empty();
                        $("#teacher_reamrkmaster").show();
                        $('#teacher_reamrkmaster').append(msg.d[0].Name);

                    },
                    error: function (msg) {


                    }





                });

            }
            function getdisplinemasterdata() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/getdisplinemasterdata",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {



                        $("#displinemaster").empty();
                        $("#displinemaster").show();
                        $('#displinemaster').append(msg.d[0].Name);

                    },
                    error: function (msg) {


                    }





                });

            }

            function getdata() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/getdata",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {



                        $("#displinemaster").empty();
                        $("#displinemaster").show();
                        $('#displinemaster').append(msg.d[0].Name);

                    },
                    error: function (msg) {


                    }





                });

            }
            function fngettestheader(classid) {

                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fngettestheader",
                    data: "{std:'" + classid + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {

                        if (msg.d.length > 0) {
                            debugger;
                            ///// AssignvalueTextBoxes(msg.d[0]);

                            $("#test_namemaster").empty();
                            $('#test_namemaster').append(msg.d[0].Name);
                            $("#test_namemaster").show();
                        }
                        else {
                            jAlert('Record not found', 'Information Message', function (r) { $('#txtfeetype').focus(); });

                        }



                        debugger;
                        //                $("#ddl_class").empty();
                        //                $("#ddl_class").append("<option value='0'>SELECT</option>");
                        ////                for (var i = 0; i < msg.d.length; i++) {
                        //                    $("#ddl_class").append("<option  value='" + (msg.d[i].Name).toUpperCase() + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        //                }
                    },
                    error: function (msg) {
                        jAlert('create subject', 'Error Message', function (r) {
                        });
                    }


                });
            }

            function fninsert_test_header(std) {
                debugger;
                $('#Examwait').show();
                var rows = $('#test_namemaster tr').length - 2;
                var rows1 = 0;
                $('#test_namemaster tr').each(function () {
                    debugger;
                    var name = "";
                    var discription = "";
                    name = $(this).find(".test_headrname").val();
                    discription = $(this).find(".test_description").val();
                    var id = "";
                    id = $(this).find(".test_headrname").attr('id');
                    debugger;

                    if (typeof id !== "undefined") {
                        debugger;

                        $.ajax({

                            type: "POST",
                            url: "workingdaymaster.aspx/update_test_header",
                            data: "{id:'" + id + "',name:'" + name + "', discription:'" + discription + "',std: '" + std + "'}",
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (msg) {

                                if (msg.d.length > 0) {

                                    debugger;
                                    rows1 = rows1 + 1;
                                    $('#textexam').empty();
                                    $('#textexam').append(((rows1 / rows) * 100).toFixed(0) + '%');
                                    if (rows1 == rows) {
                                        $('#Examwait').hide();
                                        jAlert(' ✅ record updated 🎉', 'suceess Message', function (r) {
                                        });
                                        return;
                                    }
                                }
                                else {

                                }



                                debugger;

                            },
                            error: function (msg) {
                                jAlert('create subject', 'Error Message', function (r) {
                                    $('#Examwait').hide();
                                });
                            }


                        });



                    }

                });



            }
            function fnget_signature() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/signature",
                    data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#ddlSingteacher").empty();
                        $("#ddlSingteacher").append("<option value='0'>SELECT</option>");
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlSingteacher").append("<option value='" + msg.d[i].ID + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        }
                    },
                    error: function (msg) {
                        jAlert('create subject', 'Error Message', function (r) {
                        });
                    }


                });
            }

            function fnget_subject_garde(std) {

                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fnget_subject_garde",
                    data: "{std:'" + std + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {

                        if (msg.d.length > 0) {
                            debugger;
                            ///// AssignvalueTextBoxes(msg.d[0]);

                            $("#suject_list_grade").empty();
                            $('#suject_list_grade').append(msg.d[0].Name);
                        }
                        else {
                            jAlert('Record not found', 'Information Message', function (r) { $('#txtfeetype').focus(); });

                        }



                        debugger;
                        //                $("#ddl_class").empty();
                        //                $("#ddl_class").append("<option value='0'>SELECT</option>");
                        ////                for (var i = 0; i < msg.d.length; i++) {
                        //                    $("#ddl_class").append("<option  value='" + (msg.d[i].Name).toUpperCase() + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        //                }
                    },
                    error: function (msg) {
                        jAlert('create subject', 'Error Message', function (r) {
                        });
                    }


                });
            }
            function fnget_standard_for_subject_grade() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fnget_standard",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#ddl_class").empty();
                        $("#ddl_class").append("<option value='0'>SELECT STANDARD</option>");
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddl_class").append("<option  value='" + (msg.d[i].Name).toUpperCase() + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        }
                    },
                    error: function (msg) {
                        jAlert('create subject', 'Error Message', function (r) {
                        });
                    }


                });
            }
            function fnget_standard_for_exammaster() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fnget_standard_examheader",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#ddl_class_exammaster").empty();
                        $("#ddl_class_exammaster").append("<option value='0'>SELECT STANDARD</option>");
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddl_class_exammaster").append("<option  value='" + (msg.d[i].Name).toUpperCase() + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        }
                    },
                    error: function (msg) {
                        jAlert('create subject', 'Error Message', function (r) {
                        });
                    }


                });
            }
            function fnget_standard_for_testheader() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fnget_standard_for_testheader",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#ddl_class_testheader").empty();
                        $("#ddl_class_testheader").append("<option value='0'>SELECT</option>");
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddl_class_testheader").append("<option  value='" + (msg.d[i].Name).toUpperCase() + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        }
                    },
                    error: function (msg) {
                        jAlert('create subject', 'Error Message', function (r) {
                        });
                    }


                });
            }
            function fnget_standard_for_nontestheader() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fnget_standard_for_nontestheader",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#ddl_class_non_testheader").empty();
                        $("#ddl_class_non_testheader").append("<option value='0'>SELECT</option>");
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddl_class_non_testheader").append("<option  value='" + (msg.d[i].Name).toUpperCase() + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        }
                    },
                    error: function (msg) {
                        jAlert('create subject', 'Error Message', function (r) {
                        });
                    }


                });
            }
            function fnget_standard_for_subject_group() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fnget_standard",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#Select1").empty();
                        $("#Select1").append("<option value='0'>SELECT STANDARD</option>");
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#Select1").append("<option  value='" + (msg.d[i].Name).toUpperCase() + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        }
                    },
                    error: function (msg) {
                        jAlert('create subject', 'Error Message', function (r) {
                        });
                    }


                });
            }
            function fninsert_exammaster() {
                debugger;
                var exam = "";
                var id = "";
                exam = $('#text_exam_name')[0].value;
                id = $('#text1')[0].value;

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fninsert_exammaster",
                    data: "{exam:'" + exam + "', id: '" + id + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    deleteRow('tbl_exam_master', 0);
                                    addTableRow_exammaster('#tbl_exam_master', msg);
                                } else {
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#ddlbatchcode').focus();
                                    });
                                }
                            }
                        }
                    },
                    error: function () {
                        /// jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function fngestandardseqnce() {

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fngestandardseqnce",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    deleteRow('tbl_standard_sqnc', 0);
                                    addTableRow_standardsqnc('#tbl_standard_sqnc', msg);
                                } else {
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#ddlbatchcode').focus();
                                    });
                                }
                            }
                        }
                    },
                    error: function () {
                        /// jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function fngetexammaster() {

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fngetexammaster",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    deleteRow('tbl_exam_master', 0);
                                    addTableRow_exammaster('#tbl_exam_master', msg);
                                } else {
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#ddlbatchcode').focus();
                                    });
                                }
                            }
                        }
                    },
                    error: function () {
                        /// jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function fngetmonth_master() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fngetmonth_master",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    deleteRow('tbl_month', 0);
                                    addTableRow_month_master('#tbl_month', msg);
                                } else {
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#ddlbatchcode').focus();
                                    });
                                }
                            }
                        }
                    },
                    error: function () {
                        /// jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function fngetsignature_header() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fngetsignature_header",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    deleteRow('bottam_signature', 0);
                                    addTableRow_signatureheader('#bottam_signature', msg);


                                } else {
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#ddlbatchcode').focus();
                                    });
                                }
                            }
                        }
                    },
                    error: function () {
                        /// jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function fngetmonthcountdata() {

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fngetmonthcountdata",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    deleteRow('tbl_select_month_count', 0);
                                    addTableRow_monthcount('#tbl_select_month_count', msg);
                                } else {
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#ddlbatchcode').focus();
                                    });
                                }
                            }
                        }
                    },
                    error: function () {
                        /// jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function fngetexamnamedata() {

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fngetexamnamedata",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    deleteRow('tblheadernameofresult', 0);
                                    addTableRow_examnme('#tblheadernameofresult', msg);

                                } else {
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#ddlbatchcode').focus();
                                    });
                                }
                            }
                        }
                    },
                    error: function () {
                        /// jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function fnget_logo_header() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fnget_logo_header",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {

                                    Assignvalue(msg);




                                } else {
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#ddlbatchcode').focus();
                                    });
                                }
                            }
                        }
                    },
                    error: function () {
                        /// jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function Assignvalue(msg) {
                debugger;
                if (msg.d[0].Stream == "True") {

                    $('#HEADER').prop('checked', 'checked');

                }
                else {

                    $('#HEADER').prop('checked', false);
                }
                if (msg.d[0].School == "True") {

                    $('#LOGO').prop('checked', 'checked');

                }
                else {

                    $('#LOGO').prop('checked', false);
                }
                if (msg.d[0].Name == "True") {

                    $('#ADDRESS').prop('checked', 'checked');

                }
                else {

                    $('#ADDRESS').prop('checked', false);
                }
                if (msg.d[0].Monday == "True") {

                    $('#BARCODE').prop('checked', 'checked');

                }
                else {

                    $('#BARCODE').prop('checked', false);
                }
                if (msg.d[0].Wednesday == "True") {

                    $('#WATERMARK').prop('checked', 'checked');

                }
                else {

                    $('#WATERMARK').prop('checked', false);
                }
                if (msg.d[0].THE == "True") {

                    $('#LAYOUT').prop('checked', 'checked');

                }
                else {

                    $('#LAYOUT').prop('checked', false);
                }
            }
            function DoBlur(fld) {
                fld.className = 'normalfld';
                var IsCorrect = true;
                if (fld.value == "")
                    fld.value = "0";

                $('#txtTotal')[0].value = parseInt($('#txtJune')[0].value == "" ? "0" : $('#txtJune')[0].value) + parseInt($('#txtJuly')[0].value == "" ? "0" : $('#txtJuly')[0].value) + parseInt($('#txtAug')[0].value == "" ? "0" : $('#txtAug')[0].value) +
                    parseInt($('#txtSep')[0].value == "" ? "0" : $('#txtSep')[0].value) + parseInt($('#txtOct')[0].value == "" ? "0" : $('#txtOct')[0].value) + parseInt($('#txtNov')[0].value == "" ? "0" : $('#txtNov')[0].value) +
                    parseInt($('#txtDec')[0].value == "" ? "0" : $('#txtDec')[0].value) + parseInt($('#txtJan')[0].value == "" ? "0" : $('#txtJan')[0].value) + parseInt($('#txtFeb')[0].value == "" ? "0" : $('#txtFeb')[0].value) +
                    parseInt($('#txtMar')[0].value == "" ? "0" : $('#txtMar')[0].value) + parseInt($('#txtApr')[0].value == "" ? "0" : $('#txtApr')[0].value);
                if (fld.value != "" && fld.value != "0") {
                    if (fld.id == "txtJune" || fld.id == "txtSep" || fld.id == "txtNov" || fld.id == "txtApr") {
                        if (parseInt(fld.value) > 30) {
                            jAlert('Please check Days it exceeds than 30 Days.', 'Warning Message', function (r) {
                                IsCorrect = false;
                                fld.focus();
                            });
                            return;
                        }
                    }
                    else if (fld.id == "txtJuly" || fld.id == "txtAug" || fld.id == "txtOct" || fld.id == "txtDec" || fld.id == "txtJan" || fld.id == "txtMar") {
                        if (parseInt(fld.value) > 31) {
                            jAlert('Please check Days it exceeds than 31 Days.', 'Warning Message', function (r) {
                                IsCorrect = false;
                                fld.focus();
                            });
                            return;
                        }
                    }
                    else if (fld.id == "txtFeb") {

                        if (parseInt(fld.value) > 29) {
                            jAlert('Please check Days of February it exceeds than 29 Days.', 'Warning Message', function (r) {
                                IsCorrect = false;
                                fld.focus();
                            });
                            return;
                        }
                    }
                }

                return IsCorrect;
            }
            function getstandard(sctr) {
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{}",
                    url: "workingdaymaster.aspx/fnget_standard",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $("#tdadditional").empty();
                        $("#tdadditional").append("<option value='0'>SELECT</option>");
                        $.each(JSON.parse(msg.d), function (index, obj) {
                            $("#tdadditional").append("<option value='" + obj.ID + "'>" + obj.Additional_Type + "</option>");
                        });
                    },
                    error: function (msg) {
                        jAlert('Miscellaneous cannot be added. Try again.', 'Error Message', function (r) {
                        });
                    }
                });
            }
            function fninsertcourse() {
                debugger;
                var result;

                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please enter Section.', 'Information Message', function (r) { $('#txtbatchno').focus(); }); return;
                }
                if ($('#ddlclass option:selected').val() == "0") {
                    jAlert('Please enter standard.', 'Information Message', function (r) { $('#txtbatchno').focus(); }); return;
                }
                $('#btnsubmit').attr('disabled', 'disabled');
                var ListDetails = [$('#ddlbatch option:selected').text(), $('#ddlclass option:selected').text(),
                $('#txtJune')[0].value, $('#txtJuly')[0].value, $('#txtAug')[0].value, $('#txtSep')[0].value,
                $('#txtOct')[0].value, $('#txtNov')[0].value, $('#txtDec')[0].value, $('#txtJan')[0].value,
                $('#txtFeb')[0].value, $('#txtMar')[0].value, $('#txtApr')[0].value, $('#txtTotal')[0].value,
                $('input[name=radiobutton]:checked').val(), $('#txtMay')[0].value // 15
                ];
                var jsonText = JSON.stringify({ ilist: ListDetails });
                //call ajax method to update
                $.ajax
                    ({
                        type: "POST",
                        data: jsonText,
                        url: "workingdaymaster.aspx/InsertupdateAttendanceDetails",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        async: false,
                        success: function (msg) {
                            debugger;
                            result = msg.d;
                        },
                        error: function (msg) {
                            jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            });
                            return;
                        }
                    });

                if (result != "") {
                    if (result != "Error") {
                        if (result != "null" && result != null) {
                            if (result == "-2") {
                                jAlert('Working Details already exists.', 'Information Message', function (r) {
                                    $('#btnsubmit').attr('disabled', null);
                                });
                            }
                            else {
                                switch ($('input[name=radiobutton]:checked').val()) {
                                    case "-1":
                                        jAlert('Error in updation', 'Information Message', function (r) { });
                                        break;
                                    case "1":
                                        jAlert('Working Details inserted.', 'Information Message', function (r) { });
                                        $('#btnsubmit').attr('disabled', true);
                                        break;
                                    case "2":
                                        jAlert('Working Details updated.', 'Information Message', function (r) { });
                                        $('#btnupdate').attr('disabled', true);
                                        break;
                                    default:
                                        jAlert('Working Details not updated.', 'Information Message', function (r) { });
                                        break;
                                }
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Working Details', 'Error Message', function (r) { });
                            return;
                        }
                    }
                    else {
                        jAlert('Error occured while inserting subject details', 'Error Message', function (r) { });
                        return;
                    }
                }
                else {
                    jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) { });
                    return;
                }

            }

            function fngetData() {
                debugger;
                if ($('input[name=radiobutton]:checked').val() == 1) {
                    fnGetExistingDetails();
                }
                else if ($('input[name=radiobutton]:checked').val() == 19) {

                }
                else {
                    fnGetExistingDetails();
                }

            }
            //    function fnGetExistingDetails() {
            //        debugger;
            //        if ($('#ddlbatch option:selected').val() == "0") {
            //            jAlert('Please Enter Section code.', 'Information Message', function (r) {
            //            });
            //            return;
            //        }
            //        if ($('#ddlclass option:selected').val() == "0") {
            //            jAlert('Please Enter standard.', 'Information Message', function (r) {
            //            });
            //            return;
            //        }
            //        $.ajax({
            //            type: "POST",
            //            url: "workingdaymaster.aspx/GetExistingAttendanceDetails",
            //            data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',Std:'" + $('#ddlclass option:selected').val() + "'}",
            //            contentType: "application/json; charset=utf-8",
            //            dataType: "json",
            //            success: function (msg) {
            //                debugger;
            //                if (msg.d.length > 0) {
            //                    AssignvalueTextBoxes(msg.d[0]);
            //                }
            //                else {
            //                    jAlert('Record not found', 'Information Message', function (r) { });
            //                }
            //            },
            //            error: function () {
            //                jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
            //            }
            //        });
            //    }
            function fnGetExistingDetails() {
                debugger;
                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please Enter Section code.', 'Information Message', function (r) {
                    });
                    return;
                }
                if ($('#ddlclass option:selected').val() == "0") {
                    jAlert('Please Enter standard.', 'Information Message', function (r) {
                    });
                    return;
                }
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/GetExistingAttendanceDetails",
                    data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',Std:'" + $('#ddlclass option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    //            success: function (msg) {
                    //                debugger;
                    //                if (msg.d.length > 0) {
                    //                    AssignvalueTextBoxes(msg.d[0]);
                    //                }
                    //                else {
                    //                    jAlert('Record not found', 'Information Message', function (r) { });
                    //                }
                    //            },
                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    deleteRow('autocompleteTable', 0);
                                    addTableRow('#autocompleteTable', msg);

                                } else {
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#ddlbatchcode').focus();
                                    });
                                }
                            }
                        }
                    },
                    error: function () {
                        /// jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }

            function addTableRow_stnd(jQtable, msg) {
                debugger;
                //  deleteRow('autocompleteTable',0);
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i < n; i++) {
                            switch (i) {


                                case 0:

                                    tds += "<td style='width:30%;'align='center' >";
                                    tds += msg.d[z].Name;

                                    tds += "</td>";
                                    break;
                                    //                        case 1:
                                    //                            tds += "<td style='width:50%;'align='left' >";

                                    //                            tds += "<input class='standard_seq' name='standard_seq' style='width:100%;' id='" + msg.d[z].ID + "' value='" + msg.d[z].Jun + "' >";

                                    //                            tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:15%;'align='center' >";
                                    /// tds += "<a href='#' onclick='funupdate_signaturehead('" + msg.d[z].ID  +"')' class='btn btn-info btn-xs'><b>SUBMIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                    tds += "<a href='#' onclick=fnget_subject('" + msg.d[z].Name + "') class='btn btn-info btn-xs'><b>VIEW</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                    /// tds += "<input style='width:100%;' value='" + msg.d[z].Exam + "' id='textexammastername_" + msg.d[z].ID + "'>";

                                    tds += "</td>";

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


            function fnget_subject(standard) {
                debugger;

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fnget_subject",
                    data: "{Std:'" + standard + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    //            success: function (msg) {
                    //                debugger;
                    //                if (msg.d.length > 0) {
                    //                    AssignvalueTextBoxes(msg.d[0]);
                    //                }
                    //                else {
                    //                    jAlert('Record not found', 'Information Message', function (r) { });
                    //                }
                    //            },
                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    deleteRow('suject_list', 0);
                                    addTableRow_suject_list('#suject_list', msg);
                                } else {
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#ddlbatchcode').focus();
                                    });
                                }
                            }
                        }
                    },
                    error: function () {
                        /// jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function addTableRow_suject_list(jQtable, msg) {
                debugger;
                //  deleteRow('autocompleteTable',0);
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);
                var pre_grp_id = "";
                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i < n; i++) {
                            switch (i) {


                                case 0:
                                    tds += "<td style='width:5%;'align='center' >";

                                    tds += "<input  name='checkbox_subject'  onclick=chk_updation(" + count + ") value='" + count + "' type='checkbox' id='_" + count + "' class='chk_update' />";

                                    tds += "</td>";
                                    tds += "<input type='hidden' id='hidden_" + count + "' name='custId' value='" + msg.d[z].GRNumber + "'>";
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].subject1;

                                    tds += "</td>";
                                    break;
                                //                        case 1: 
                                //                            tds += "<td style='width:50%;'align='left' >"; 

                                //                            tds += "<input  class='standard_seq' name='standard_seq' style='width:100%;' id='" + msg.d[z].ID + "' value='" + msg.d[z].ID + "' >"; 

                                //                            tds += "</td>"; 
                                //                            break; 
                                case 1:

                                    if (parseInt(msg.d[z].Monday) > 1) {
                                        if (pre_grp_id == msg.d[z].ID) {

                                        }
                                        else {
                                            tds += "<td  style='border 1px solid black; background-color: #96D4D4; vertical-align:middle;' rowspan='" + msg.d[z].Monday + "' style='width:50%;'align='center' > " + msg.d[z].Name + "";
                                            tds += "</td>";
                                        }

                                        pre_grp_id = msg.d[z].ID;
                                    }
                                    else {
                                        tds += "<td style='width:20%;'align='left' >";
                                        tds += "</td>";

                                    }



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

                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;

                    tds = "<tr class='odd'>";



                    tds += "<td style='width:20%;'align='center'  colspan='3'>";

                    tds += "<a href='#' onclick=fnget_group_subjectinsert(1) class='btn btn-info btn-xs'><b>MERGED</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a> "
                    tds += "<a href='#' onclick=fnget_group_subjectinsert(0) class='btn btn-info btn-xs'><b>UNMERGED</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                    tds += "</td>";
                    tds += '</tr>';

                    $(this).append(tds);
                });






            }
            function fnget_grade_subjectinsert() {
                debugger;
                var array = [];
                $("input:checkbox[name=checkbox_subject_for_grade]:checked").each(function () {

                    array.push($(this).val());
                });

                console.log(array.join(", "));
                var gardesubject = array.join(", ");
                array = [];
                $("input:checkbox[name=checkbox_subject_for_display]:checked").each(function () {

                    array.push($(this).val());
                });
                var displaysubject = array.join(", ");
                $.ajax({



                    type: "POST",
                    url: "workingdaymaster.aspx/insertgradesubject",
                    data: "{std:'" + $('#ddl_class option:selected').text() + "',subject_code_grade:'" + gardesubject + "',subject_code_display:'" + displaysubject + "' }",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;

                        if (msg.d == "100") {
                            jAlert('Grade  updated Successfully', 'Information Message');
                            fnget_subject($('#ddl_class option:selected').text());
                        }


                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) { $('#ddlbatch').focus(); });
                    }
                });
            }
            function fnget_group_subjectinsert(i) {
                debugger;

                var array = [];
                $("input:checkbox[name=checkbox_subject]:checked").each(function () {

                    array.push($(this).val());
                });

                console.log(array.join(", "));
                var dummy = array.join(", ");
                var d = dummy;
                if (i == 1) {
                    if (dummy != "") {

                        var foo = prompt('Please Enter Group Name for Merged Group.');
                        debugger;

                        while (foo.trim() === "") {
                            foo = prompt('Please Enter Group Name for Merged Group.');
                        }

                        console.log("Group Name Entered: " + foo);
                        if (foo == null) {
                            return foo;
                        }
                        let bar = confirm('Confirm or deny');
                        if (bar == false) {
                            return;
                        }
                    }
                }
                $.ajax({



                    type: "POST",
                    url: "workingdaymaster.aspx/insertgroupsubject",
                    data: "{std:'" + $('#Select1 option:selected').text() + "',subject_code:'" + dummy + "' ,ismerged:'" + i + "',GroupName:'" + foo + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;

                        if (msg.d == "100") {
                            jAlert('Group updated Successfully', 'Information Message');
                            fnget_subject($('#Select1 option:selected').text());
                        }

                        ///jAlert('Success Message ', 'Group updated Successfully', function (r) { $('#ddlbatch').focus(); });
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) { $('#ddlbatch').focus(); });
                    }
                });
            }
            function chk_updation(id) {
                debugger;
                $('.chk_update').each(function () {
                    debugger;

                    //// $(this).attr('disabled', 'disabled');
                    if ($(this).prop('checked') == true) {
                        debugger;

                    }
                    else {
                        debugger;
                        $(this).attr('disabled', 'disabled');
                    }

                })
                debugger;
                var idprivious = parseInt(id) - 1;
                var idnext = parseInt(id) + 1;
                /// $('#chk_1').prop('disabled', false);
                $('#_' + id).removeAttr("disabled");
                $('#_' + idprivious).removeAttr("disabled");
                $('#_' + idnext).removeAttr("disabled");


            }
            function addTableRow_standardsqnc(jQtable, msg) {
                debugger;
                //  deleteRow('autocompleteTable',0);
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i < n; i++) {
                            switch (i) {


                                case 0:

                                    tds += "<td style='width:30%;'align='left' >";
                                    tds += msg.d[z].strClass;

                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:50%;'align='left' >";

                                    tds += "<input class='standard_seq' name='standard_seq' style='width:100%;' id='" + msg.d[z].ID + "' value='" + msg.d[z].Jun + "' >";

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
            function fninsert_standardseqnc_() {
                $('#wait').show();
                fninsert_standardseqnc();
                fngestandardseqnce();
                ///jAlert('update successfully ', 'Information Message');
                $('#wait').hide();

            }

            function fninsert_standardseqnc() {
                debugger;
                $('#wait').show();
                var id = '';
                var sqnno = '';

                $('.standard_seq').each(function () {
                    debugger;
                    id = $(this).attr('id');
                    sqnno = $(this).val();
                    $.ajax({

                        type: "POST",
                        url: "workingdaymaster.aspx/insert_stdardseq",
                        data: "{ID:'" + id + "',sqno:'" + sqnno + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d.length > 0) {
                                if (msg.d.Remark1 == "100") {
                                    jAlert('update successfully ', 'Information Message');
                                }

                            }
                            else {
                                jAlert('Record not found', 'Information Message', function (r) { $('#ddlbatch').focus(); });
                            }
                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) { $('#ddlbatch').focus(); });
                        }
                    });


                })

                $('#wait').hide();
            }
            function addTableRow_monthcount(jQtable, msg) {
                debugger;
                //  deleteRow('autocompleteTable',0);
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i < n; i++) {
                            switch (i) {


                                case 0:

                                    tds += "<td style='width:30%;'align='left' >";
                                    tds += msg.d[z].Exam;

                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:50%;'align='left' >";

                                    tds += "<input style='width:100%;' value='" + msg.d[z].Name + "' id='examnamemonth_" + msg.d[z].ID + "' >";

                                    tds += "</td>";
                                    break;
                                case 2:
                                    debugger;
                                    tds += "<td style='width:50%;'align='center' >";

                                    tds += msg.d[z].Month_String;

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

            function insert_teacherreamarkmaster(remarkmaster) {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/insert_teacherreamarkmaster",
                    data: "{remarkmaster:'" + remarkmaster + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {

                        jAlert(msg.d[0].Remark1, 'ALERT ', function (r) {

                        });

                        //                $("#displinemaster").empty();
                        //                $("#displinemaster").show();
                        //                $('#displinemaster').append(msg.d[0].Name);

                    },
                    error: function (msg) {


                    }

                });
                getdata_teacher_remark();
            }

            function insert_displinmaster(remarkmaster) {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/insert_displinmaster",
                    data: "{remarkmaster:'" + remarkmaster + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {

                        jAlert(msg.d[0].Remark1, 'ALERT ', function (r) {

                        });

                        //                $("#displinemaster").empty();
                        //                $("#displinemaster").show();
                        //                $('#displinemaster').append(msg.d[0].Name);

                    },
                    error: function (msg) {


                    }

                });
                getdisplinemasterdata();
            }
            function addTableRow_examnme(jQtable, msg) {
                debugger;
                //  deleteRow('autocompleteTable',0);
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i < n; i++) {
                            switch (i) {


                                case 0:

                                    tds += "<td style='width:30%;'align='left' >";
                                    tds += msg.d[z].Exam;

                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:50%;'align='left' >";

                                    if (msg.d[z].Name == 'ENTER EXAM NAME FOR DISPLAY') {
                                        tds += "<input style='width:100%; background-color: GreenYellow; ' value='" + msg.d[z].Name + "' id='examname_" + msg.d[z].ID + "'>";
                                    }
                                    else {
                                        tds += "<input style='width:100%;' value='" + msg.d[z].Name + "' id='examname_" + msg.d[z].ID + "'>";
                                    }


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


            function funupdate_signaturehead(ID) {
                debugger;
                var first = "";
                var second = "";
                var third = "";
                var substring = "'";
                var idno = "";
                first = $('#FIRST_' + ID + '')[0].value;
                second = $('#SECOND_' + ID + '')[0].value;
                third = $('#THIRD_' + ID + '')[0].value;

                idno = ID.toString();

                var ListDetails = [
                    first,
                    second,
                    third,
                    idno

                    //0}
                ]
                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax({


                    type: "POST",
                    data: jsonText,
                    url: "workingdaymaster.aspx/funupdate_signaturehead",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d != "" && msg.d != "null" && msg.d != null && msg.d != "Error") {
                            jAlert('Record Updated', 'Information Message', function (r) { }); addTableRow_signatureheader
                        } else {
                            //// jAlert('Record not found', 'Information Message', function (r) { $('#ddlbatch').focus(); });
                        }
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) { $('#ddlbatch').focus(); });
                    }
                });
            }
            function addTableRow_signatureheader(jQtable, msg) {
                debugger;
                //  deleteRow('autocompleteTable',0);
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";
                        var substring = "'";
                        for (var i = 0; i < n; i++) {
                            switch (i) {


                                case 0:

                                    tds += "<td style='width:15%;'align='left' >";
                                    // tds += msg.d[z].ID;
                                    tds += msg.d[z].BatchCode;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:20%;'align='left' >";
                                    if (msg.d[z].Name.includes(substring)) {

                                        msg.d[z].Name = msg.d[z].Name.replace("'", "_");

                                    }
                                    tds += "<input class='replace' style='width:100%;' value='" + msg.d[z].Name + "' id='FIRST_" + msg.d[z].ID + "'>";

                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:20%;'align='left' >";
                                    if (msg.d[z].Name1.includes(substring)) {

                                        msg.d[z].Name1 = msg.d[z].Name1.replace("'", "_");

                                    }

                                    tds += "<input class='replace' style='width:100%;' value='" + msg.d[z].Name1 + "' id='SECOND_" + msg.d[z].ID + "'>";

                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:20%;'align='left' >";

                                    if (msg.d[z].subject1.includes(substring)) {

                                        msg.d[z].subject1 = msg.d[z].subject1.replace("'", "_");

                                    }

                                    tds += "<input  class='replace' style='width:100%;' value='" + msg.d[z].subject1 + "' id='THIRD_" + msg.d[z].ID + "'>";

                                    tds += "</td>";
                                    break;
                                case 4:
                                    tds += "<td style='width:15%;'align='left' >";
                                    /// tds += "<a href='#' onclick='funupdate_signaturehead('" + msg.d[z].ID  +"')' class='btn btn-info btn-xs'><b>SUBMIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                    tds += "<a href='#' onclick='funupdate_signaturehead(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>SUBMIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                    /// tds += "<input style='width:100%;' value='" + msg.d[z].Exam + "' id='textexammastername_" + msg.d[z].ID + "'>";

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

                replce();
            }
            function replce() {
                debugger;
                substring = "_";
                var ids = "";
                $('.replace').each(function () {
                    debugger;
                    var input = $(this).val();
                    if (input.includes(substring)) {
                        debugger;
                        input = input.replace("_", "'");
                        ids = $(this).attr('id');
                        $('#' + ids + '')[0].value = input;


                        ////this).value() = input;
                    }

                });

            }
            function addTableRow_month_master(jQtable, msg) {
                debugger;
                //  deleteRow('autocompleteTable',0);
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i < n; i++) {
                            switch (i) {


                                case 0:

                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].Name;

                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:10%;'align='left' >";
                                    //                            tds += msg.d[z].Day;
                                    //tds += "<input value='" + msg.d[z].Day + "' id='text_" + msg.d[z].Jun + "'  onkeydown = fnkeydown('" + msg.d[z].Jun + "');>";
                                    tds += "<input value='" + msg.d[z].Month + "' id='textmonth_" + msg.d[z].ID + "'>";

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
            function addTableRow_exammaster(jQtable, msg) {
                debugger;
                //  deleteRow('autocompleteTable',0);
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i < n; i++) {
                            switch (i) {


                                case 0:

                                    tds += "<td style='width:30%;'align='left' >";
                                    tds += msg.d[z].StuSchool;

                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:50%;'align='left' >";

                                    tds += "<input style='width:100%;' value='" + msg.d[z].Exam + "' id='textexammastername_" + msg.d[z].ID + "'>";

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
            function addTableRow(jQtable, msg) {
                debugger;
                //  deleteRow('autocompleteTable',0);
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    jQtable.each(function () {
                        var $table = $(this);
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i < n; i++) {
                            switch (i) {


                                case 0:

                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].Month_String;

                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:10%;'align='left' >";
                                    //                            tds += msg.d[z].Day;
                                    //tds += "<input value='" + msg.d[z].Day + "' id='text_" + msg.d[z].Jun + "'  onkeydown = fnkeydown('" + msg.d[z].Jun + "');>";
                                    tds += "<input value='" + msg.d[z].Day + "' id='text_" + msg.d[z].Jun + "'>";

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

            function fnkeydown(monthnumber) {
                debugger;
                var id = "";
                id = '#text_' + monthnumber + '';
                $(id).on('keydown', function (e) {

                    var key = e.which;
                    var id = e.target.id;
                    if (key == 13) {
                        fnisertdata(days, monthnumber, id);

                    }
                });
            }
            function fnisertdata(days, monthnumber, id) {
                debugger;

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/insertdata",
                    data: "{days:'" + days + "',monthnumber:'" + monthnumber + "',standard:'" + $('#ddlclass option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    //            success: function (msg) {
                    //                debugger;
                    //                if (msg.d.length > 0) {
                    //                    AssignvalueTextBoxes(msg.d[0]);
                    //                }
                    //                else {
                    //                    jAlert('Record not found', 'Information Message', function (r) { });
                    //                }
                    //            },
                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    id = '#text_' + monthnumber + '';
                                    $(id).css({
                                        "background-color": "#c1d8fd"
                                    });
                                    //addTableRow('#autocompleteTable', msg);
                                } else {
                                    //                            jAlert('Record not found.', 'Information Message', function (r) {
                                    //                                $('#ddlbatchcode').focus();
                                    //                            });
                                }
                            }
                        }
                    },
                    error: function () {
                        //  jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function fnisertdata_monthmaster(month_sq, id) {
                debugger;

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/fnisertdata_monthmaster",
                    data: "{MonthID:'" + month_sq + "',month_no:'" + id + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    //            success: function (msg) {
                    //                debugger;
                    //                if (msg.d.length > 0) {
                    //                    AssignvalueTextBoxes(msg.d[0]);
                    //                }
                    //                else {
                    //                    jAlert('Record not found', 'Information Message', function (r) { });
                    //                }
                    //            },
                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    $('#textmonth_' + id).css({
                                        "background-color": "#d1ffaf"
                                    });
                                    //addTableRow('#autocompleteTable', msg);
                                } else {
                                    //                            jAlert('Record not found.', 'Information Message', function (r) {
                                    //                                $('#ddlbatchcode').focus();
                                    //                            });
                                }
                            }
                        }
                    },
                    error: function () {
                        //  jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function fnisertdata_exammaster(exam_name, id) {

                debugger;

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/updatetdata_exammaster",
                    data: "{id:'" + id + "',exam_name:'" + exam_name + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    $('#textexammastername_' + id).css({
                                        "background-color": "#D6E5F5"
                                    });

                                    addTableRow('#autocompleteTable', msg);

                                } else {
                                    //                            jAlert('Record not found.', 'Information Message', function (r) {
                                    //                                $('#ddlbatchcode').focus();
                                    //                            });
                                }
                            }
                        }
                    },
                    error: function () {
                        //  jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function fnisertdata_month_count(month_count, id, munths) {

                debugger;

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/insertdata_month_count",
                    data: "{id:'" + id + "',monthcount:'" + month_count + "',munths:'" + munths + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    //            success: function (msg) {
                    //                debugger;
                    //                if (msg.d.length > 0) {
                    //                    AssignvalueTextBoxes(msg.d[0]);
                    //                }
                    //                else {
                    //                    jAlert('Record not found', 'Information Message', function (r) { });
                    //                }
                    //            },
                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    $('#examnamemonth_' + id).css({
                                        "background-color": "#D6E5F5"
                                    });
                                    $('#stmonth_' + id).css({
                                        "background-color": "#D6E5F5"
                                    });
                                    $('#endmonth_' + id).css({
                                        "background-color": "#D6E5F5"
                                    });
                                    addTableRow('#autocompleteTable', msg);
                                } else {
                                    //                            jAlert('Record not found.', 'Information Message', function (r) {
                                    //                                $('#ddlbatchcode').focus();
                                    //                            });
                                }
                            }
                        }
                    },
                    error: function () {
                        //  jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }


            function edit_remark(ids) {
                debugger;
                var id = ids;
            }
            function edit_teacher_remark(ids) {
                debugger;
                var id = ids;
            }

            function fn_update_remark(event, ids, remark) {
                debugger;
                var key = event.which;
                if (key == 13) {

                    $.ajax({
                        type: "POST",
                        url: "workingdaymaster.aspx/fn_update_remark",
                        data: "{ids:'" + ids + "', remark:'" + remark + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            jAlert(msg.d[0].Remark1, 'ALERT ', function (r) {

                            });



                        },
                        error: function (msg) {


                        }

                    });

                }
            }

            function update_logo_header() {

                debugger;
                var logo = "0";
                var header = "0";
                var addressed = "0";
                var barcode = "0";
                var watermark = "0"
                var border = "0"
                if ($('#HEADER').is(':checked')) {
                    header = "1";

                }
                if ($('#LAYOUT').is(':checked')) {
                    border = "1";

                }
                if ($('#LOGO').is(':checked')) {
                    logo = "1";

                }
                if ($('#ADDRESS').is(':checked')) {
                    addressed = "1";

                }
                if ($('#BARCODE').is(':checked')) {
                    barcode = "1";

                }
                if ($('#WATERMARK').is(':checked')) {
                    watermark = "1";

                }


                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/update_logo_header",
                    data: "{logo:'" + logo + "',header:'" + header + "',addressed:'" + addressed + "', barcode:'" + barcode + "',watermark:'" + watermark + "',layout:'" + border + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    //            success: function (msg) {
                    //                debugger;
                    //                if (msg.d.length > 0) {
                    //                    AssignvalueTextBoxes(msg.d[0]);
                    //                }
                    //                else {
                    //                    jAlert('Record not found', 'Information Message', function (r) { });
                    //                }
                    //            },
                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    addTableRow('#autocompleteTable', msg);
                                } else {
                                    //                            jAlert('Record not found.', 'Information Message', function (r) {
                                    //                                $('#ddlbatchcode').focus();
                                    //                            });
                                }
                            }
                        }
                    },
                    error: function () {
                        //  jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function fnisertdata_exam_name(exam_name, id) {

                debugger;

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/insertdata_exam_name",
                    data: "{id:'" + id + "',name:'" + exam_name + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (msg) {
                        console.log(msg);
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    debugger;
                                    // addTableRow('#autocompleteTable', msg);
                                    $('#examname_' + id).css({
                                        "background-color": "#c1d8fd"
                                    });
                                } else {

                                }
                            }
                        }
                    },
                    error: function () {
                        //  jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });
            }
            function AssignvalueTextBoxes(item) {
                //$('#hiddenCode')[0].value = item.BatchCode;
                $('#txtJune')[0].value = item.Jun;
                $('#txtJuly')[0].value = item.July;
                $('#txtAug')[0].value = item.Aug;
                $('#txtSep')[0].value = item.Sep;
                $('#txtOct')[0].value = item.Oct;
                $('#txtNov')[0].value = item.Nov;
                $('#txtDec')[0].value = item.Dec;
                $('#txtJan')[0].value = item.Jan;
                $('#txtFeb')[0].value = item.Feb;
                $('#txtMar')[0].value = item.March;
                $('#txtApr')[0].value = item.April;
                $('#txtMay')[0].value = item.May;
                $('#txtTotal')[0].value = item.TotalFee;
            }
            function keypress(control) {
                // if (event.keyCode == 13) {
                $(control).bind('keydown', function (e) {
                    var key = e.which;
                    if (control.id.indexOf('txtNumeric') != -1) {
                        if (key != 13) {
                            if (
                                (key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
                                (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
                                (key == 37) || (key == 39) || (key == 46) || (key == 65) || (key == 78)) {
                                //e.preventDefault();
                                return true;
                            }
                            else {
                                return false;
                            }
                        }
                        else if (key == 13) {
                            if (control.value != "") {
                                $('#' + control.id).focusNextInputField();
                            }
                        }
                    }
                    else {
                        if (key == 13) {
                            if (control.value != "") {
                                $('#' + control.id).focusNextInputField();
                            }
                        }
                    }
                });
            }
            $.fn.focusNextInputField = function () {
                return this.each(function () {
                    var fields = $(this).parents('form:eq(0),body').find('input');
                    var index = fields.index(this);
                    if (index > -1 && (index + 1) < fields.length) {
                        if (fields.eq(index + 1)[0].disabled == false)
                            fields.eq(index + 1).focus();
                        else if (fields.eq(index + 2)[0].disabled == false)
                            fields.eq(index + 2).focus();
                    }
                    return false;
                });
            };
            function deleteRow(tableID, isCheck) {
                try {
                    var table = document.getElementById(tableID);
                    var rowCount = table.rows.length;
                    debugger;
                    for (var i = 1; i < rowCount; i++) {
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

                    //replace text
                    ///  CheckCellValue(tableID);

                }
                catch (e) {
                    alert(e);
                }
            }
            function CheckCellValue(tableID) {
                debugger;
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var rowNumber = 0;
                for (var i = 0; i < rowCount; i++) {
                    var row = table.rows[i];
                    var srno = row.childNodes[1];
                    if (null != srno) {
                        if (RTrim(LTrim(srno.innerText)) != RTrim(LTrim("Sr No")) && RTrim(LTrim(srno.innerText)) != "") {
                            srno.innerText = parseInt(rowNumber) + 1;
                            rowNumber++;
                        }
                    }
                }
            }

            function toggleDropdown() {
                var list = document.getElementById("dropdownList");
                if (!layoutsLoaded) fetchLayouts();
                list.style.display = list.style.display === "block" ? "none" : "block";
            }

            var selectedImgSrc = "";
            var layoutsLoaded = false;

            function fetchLayouts() {
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/GetLayoutOptions",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        var dropdown = $('#dropdownList').empty();
                        var data = msg.d;
                        data.forEach(function (item, index) {
                            var templateName = "Template " + (index + 1);
                            var imgSrc = "../Images/" + item.ImageName + ".png";
                            var selectionClass = item.isselect == 1 ? "selected-layout" : "";

                            var div = $('<div onclick="selectItem(this, ' + item.id + ', ' + item.round + ', ' + item.border + ')" onmouseover="previewImage(this)" onmouseout="clearPreview(this)">')
                                .addClass(selectionClass)
                                .append($('<img src="' + imgSrc + '" alt="' + templateName + '">'))
                                .append($('<span>' + templateName + '</span>'));

                            dropdown.append(div);

                            if (item.isselect == 1) {
                                selectedImgSrc = imgSrc;
                                $('#sideImagePreview').attr('src', selectedImgSrc).show();
                                $('#previewPlaceholder').hide();
                                $(".dropdown-btn1").html('<span>' + templateName + '</span><i class="fa fa-chevron-down"></i>');

                                currentSelectedId = item.id;
                                currentRound = item.round;
                                currentBorder = item.border;
                                $('#layoutActionButtons').css('display', 'flex');
                            }
                        });
                        layoutsLoaded = true;
                    }
                });
            }

            function editLayout(id, round, border) {
                var newRound = prompt("Enter new Round value:", round);
                if (newRound === null) return;
                var newBorder = prompt("Enter new Border value:", border);
                if (newBorder === null) return;

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/UpdateLayout",
                    data: JSON.stringify({ id: id, round: parseInt(newRound), border: parseInt(newBorder) }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d === "success") {
                            jAlert("Layout updated successfully.", "Success");
                            fetchLayouts();
                        } else {
                            jAlert("Update failed: " + msg.d, "Error");
                        }
                    }
                });
            }

            function deleteLayout(id) {
                if (!confirm("Are you sure you want to delete this layout?")) return;

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/DeleteLayout",
                    data: JSON.stringify({ id: id }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d === "success") {
                            jAlert("Layout deleted successfully.", "Success");
                            fetchLayouts();
                        } else {
                            jAlert("Delete failed: " + msg.d, "Error");
                        }
                    }
                });
            }

            var currentSelectedId = 0;
            var currentRound = 10;
            var currentBorder = 10;

            function selectItem(element, id, round, border) {
                var btn = document.querySelector(".dropdown-btn1");
                var name = $(element).find('span').text();
                btn.innerHTML = '<span>' + name + '</span><i class="fa fa-chevron-down"></i>';
                document.getElementById("dropdownList").style.display = "none";
                selectedImgSrc = $(element).find('img').attr('src');
                $('#sideImagePreview').attr('src', selectedImgSrc).show();
                $('#previewPlaceholder').hide();

                currentSelectedId = id;
                currentRound = round || 10;
                currentBorder = border || 10;
                $('#layoutActionButtons').css('display', 'flex');

                // Backend save
                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/SelectLayout",
                    data: JSON.stringify({ id: id }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d === "success") {
                            $('.dropdown-content1 div').removeClass('selected-layout');
                            $(element).addClass('selected-layout');
                        }
                    }
                });
            }

            function handlePreviewEdit() {
                if (currentSelectedId === 0) return;

                $('#inputRound').val(currentRound);
                $('#inputBorder').val(currentBorder);

                $('#layoutActionButtons').hide();
                $('#layoutEditForm').css('display', 'flex');

                // Disable other actions
                $('.dropdown1, .upload-section').addClass('disabled-section');
            }

            function cancelLayoutEdit() {
                $('#layoutEditForm').hide();
                $('#layoutActionButtons').css('display', 'flex');

                // Re-enable other actions
                $('.dropdown1, .upload-section').removeClass('disabled-section');
            }

            function saveLayoutChanges() {
                var newRound = $('#inputRound').val();
                var newBorder = $('#inputBorder').val();

                if (newRound === "" || newBorder === "") {
                    jAlert("Please enter valid values for both fields.", "Warning");
                    return;
                }

                // Show processing indicator
                $('.save-btn').html('<i class="fa fa-spinner fa-spin"></i> Saving...').prop('disabled', true);

                $.ajax({
                    type: "POST",
                    url: "workingdaymaster.aspx/UpdateLayout",
                    data: JSON.stringify({ id: currentSelectedId, round: parseInt(newRound), border: parseInt(newBorder) }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $('.save-btn').html('<i class="fa fa-check"></i> Save').prop('disabled', false);
                        if (msg.d === "success") {
                            jAlert("Layout updated successfully.", "Success");
                            currentRound = newRound;
                            currentBorder = newBorder;
                            cancelLayoutEdit();
                            layoutsLoaded = false;
                        } else {
                            jAlert("Update failed: " + msg.d, "Error");
                        }
                    },
                    error: function () {
                        $('.save-btn').html('<i class="fa fa-check"></i> Save').prop('disabled', false);
                        jAlert("Server Error occurred.", "Error");
                    }
                });
            }

            function handlePreviewDelete() {
                if (currentSelectedId === 0) return;
                deleteLayout(currentSelectedId);
            }

            function previewImage(element) {
                var imgSrc = $(element).find('img').attr('src');
                $('#sideImagePreview').attr('src', imgSrc).show().css('transform', 'scale(1.05)');
                $('#previewPlaceholder').hide();
            }

            function clearPreview(element) {
                if (selectedImgSrc !== "") {
                    $('#sideImagePreview').attr('src', selectedImgSrc).show().css('transform', 'scale(1)');
                    $('#previewPlaceholder').hide();
                } else {
                    $('#sideImagePreview').hide().css('transform', 'scale(1)');
                    $('#previewPlaceholder').show();
                }
            }

            function closeExamwait1() {
                document.getElementById('Examwait1').style.display = 'none';
                document.getElementById('LAYOUT').checked = false;
            }

            function handleLayoutUpload(element) {
                if (element.files && element.files[0]) {
                    var file = element.files[0];
                    $('#layoutUploadStatus').text("Uploading: " + file.name + "...").css('color', '#a29bfe');

                    var reader = new FileReader();
                    reader.onload = function (e) {
                        var imageData = e.target.result;
                        $.ajax({
                            type: "POST",
                            url: "workingdaymaster.aspx/UploadLayoutImage",
                            data: JSON.stringify({ imageData: imageData }),
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (msg) {
                                if (msg.d && !msg.d.startsWith("error")) {
                                    $('#layoutUploadStatus').text("Upload Successful!").css('color', '#55efc4');
                                    selectedImgSrc = msg.d;
                                    $('#sideImagePreview').attr('src', selectedImgSrc).show();
                                    $('#previewPlaceholder').hide();

                                    // Optionally update the button text
                                    $(".dropdown-btn1").html('<span>Custom Upload: ' + file.name + '</span><i class="fas fa-chevron-down"></i>');

                                    // Add to dropdown dynamically or just show in preview
                                    layoutsLoaded = false;
                                    jAlert("Custom layout uploaded and selected.", "Success");
                                } else {
                                    $('#layoutUploadStatus').text("Upload Failed: " + (msg.d || "Unknown error")).css('color', '#ff7675');
                                }
                            },
                            error: function (xhr, status, error) {
                                $('#layoutUploadStatus').text("Upload Error: " + error).css('color', '#ff7675');
                            }
                        });
                    };
                    reader.readAsDataURL(file);
                }
            }

            $(function () {
                $('#LAYOUT').change(function () {
                    if ($(this).is(':checked')) {
                        if (!layoutsLoaded) fetchLayouts();
                        $('#Examwait1').show();
                    } else {
                        $('#Examwait1').hide();
                    }
                });
            });

        </script>
        <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
        <%-- <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">

            Examination >> Manage Result Display Masters</span>--%>
            <div align="center" style="font-size: 16px;color: red;">*Note : Pressing Enter to Save Data </div>
            <div class="header" style="color: FloralWhite; font-family: Book Antiqua; padding-left: 0px;">
                <center>
                    <%--<input type="radio" value="7" id="Radio5" checked="checked" class="inputRadio"
                        name="radiobutton" onclick="OnRadioClick(this);" />GROUP SUBJECT MASTER
                    <input type="radio" value="6" id="Radio4" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />STANDARD SEQUENCE
                    <input type="radio" value="5" id="Radio3" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />MONTH MASTER--%>
                    <input type="radio" value="10" id="Radio7" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />Exam Master
                    <input type="radio" value="3" id="Radio1" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />Evaluation Heads
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;Working Days&nbsp;&nbsp;<input type="radio"
                        value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;Marksheet Display
                    <input type="radio" value="4" id="Radio2" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;Signing Heads
                    <%-- <input type="radio" value="9" id="Radio7" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp; DESCIPLINE REMARK MASTER
                    <input type="radio" value="10" id="Radio8" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp; TEACHER REMARK MASTER
                    --%>
                </center>
            </div>
            <div class="header" style="color: FloralWhite; font-family: Book Antiqua; padding-left: 0px;">
                <center>
                    <input type="radio" value="8" id="Radio6" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />
                    Grade Subjects
                    <input type="radio" value="7" id="Radio5" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />
                    Group Subjects
                    <input type="radio" value="6" id="Radio4" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />Standard Sequence
                    <input type="radio" value="19" id="Radio19" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />Upload Signature
                    <input type="radio" value="5" id="Radio3" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />Month Sequence
                    <%-- <input type="radio" value="9" id="Radio7" checked="checked" class="inputRadio"
                        name="radiobutton" onclick="OnRadioClick(this);" />DECEIPLINE REMARK MASTER--%>
                </center>
            </div>
            <div class="form" id="workingday">
                <table id="table1" class="table table-bordered table-condensed"
                    style="width:100%; font-family:Book Antiqua">
                    <tr>
                        <td class="Label" align="right" style="width:45%">Section&nbsp &nbsp</td>
                        <td>
                            <select id="ddlbatch" style="width: 150px;" name="D1" class="form-control input-sm">
                                <option value="0">Select</option>
                            </select>
                        </td>
                    </tr>
                    <tr>
                        <td class="Label" align="right">Standard&nbsp;&nbsp</td>

                        <td class="Label" align="left" colspan="3">
                            <select id="ddlclass" style="width: 150px;" class="form-control input-sm"
                                onchange="fngetData()">
                                <option value="0">Select</option>
                            </select>
                        </td>
                    </tr>
                    <tr id="trsingteacher">
                        <td class="Label" align="right">Signature&nbsp;&nbsp</td>

                        <td class="Label" align="left" colspan="3">
                            <select id="ddlSingteacher" style="width: 150px;" class="form-control input-sm"
                                onchange="fngetData()">
                                <option value="0">Select</option>
                            </select>
                        </td>
                    </tr>
                    <tr id="trsubmit">
                        <td class="Label" colspan="2" align="center"> <input type="button" id="txtsubmit" value="Submit"
                                onclick="fnGetImage();" /></td>

                    </tr>
                </table>
                <%-- <table class="data-table" id="CodeTable"
                    style="font-size:small;width:100%; font-family:Book Antiqua">
                    <tr style="background-color:#f2f2f2;">
                        <td class="Label" style="width: 2%;" align="center">
                            Months
                        </td>
                        <td class="Label" style="width: 2%;" align="center">
                            Jun<br />
                            (30)
                        </td>
                        <td class="Label" style="width: 2%;" align="center">
                            July<br />
                            (31)
                        </td>
                        <td class="Label" style="width: 2%;" align="center">
                            Aug<br />
                            (31)
                        </td>
                        <td class="Label" style="width: 2%;" align="center">
                            Sep<br />
                            (30)
                        </td>
                        <td class="Label" style="width: 2%;" align="center">
                            Oct<br />
                            (31)
                        </td>
                        <td class="Label" style="width: 2%;" align="center">
                            Nov<br />
                            (30)
                        </td>
                        <td class="Label" style="width: 2%;" align="center">
                            Dec<br />
                            (31)
                        </td>
                        <td class="Label" style="width: 2%;" align="center">
                            Jan<br />
                            (31)
                        </td>
                        <td class="Label" style="width: 2%;" align="center">
                            Feb<br />
                            (28)
                        </td>
                        <td class="Label" style="width: 2%;" align="center">
                            Mar<br />
                            (31)
                        </td>
                        <td class="Label" style="width: 2%;" align="center">
                            Apr<br />
                            (30)
                        </td>
                        <td class="Label" style="width: 2%;" align="center">
                            May<br />
                            (31)
                        </td>
                        <td class="Label" style="width: 2%;" align="center">
                            Total<br />
                            (335)
                        </td>
                    </tr>
                    <tr style="background-color:#e6e6e6; font-family:Book Antiqua">
                        <td class="Label" style="width: 2%;" align="center">
                            Working Days
                        </td>
                        <td class="Label" style="width: 1%;" align="center">
                            <input id="txtJune" type="text" class="inputText" style="width: 28px;text-align: center;"
                                onblur="DoBlur(this);" onfocus="DoFocus(this);" maxlength="2" value="0"
                                onkeydown="fnNumericvalidation(this);" />
                        </td>
                        <td class="Label" style="width: 1%;" align="center">
                            <input id="txtJuly" type="text" class="inputText" style="width:28px;text-align: center;"
                                onblur="DoBlur(this);" onfocus="DoFocus(this);" maxlength="2" value="0"
                                onkeydown="fnNumericvalidation(this);" />
                        </td>
                        <td class="Label" style="width: 1%;" align="center">
                            <input id="txtAug" type="text" class="inputText" style="width: 28px;text-align: center;"
                                onblur="DoBlur(this);" onfocus="DoFocus(this);" maxlength="2" value="0"
                                onkeydown="fnNumericvalidation(this);" />
                        </td>
                        <td class="Label" style="width: 1%;" align="center">
                            <input id="txtSep" type="text" class="inputText" style="width: 28px;text-align: center;"
                                onblur="DoBlur(this);" onfocus="DoFocus(this);" maxlength="2" value="0"
                                onkeydown="fnNumericvalidation(this);" />
                        </td>
                        <td class="Label" style="width: 1%;" align="center">
                            <input id="txtOct" type="text" class="inputText" style="width: 28px;text-align: center;"
                                onblur="DoBlur(this);" onfocus="DoFocus(this);" maxlength="2" value="0"
                                onkeydown="fnNumericvalidation(this);" />
                        </td>
                        <td class="Label" style="width: 1%;" align="center">
                            <input id="txtNov" type="text" class="inputText" style="width: 28px;text-align: center;"
                                onblur="DoBlur(this);" onfocus="DoFocus(this);" maxlength="2" value="0"
                                onkeydown="fnNumericvalidation(this);" />
                        </td>
                        <td class="Label" style="width: 1%;" align="center">
                            <input id="txtDec" type="text" class="inputText" style="width: 28px;text-align: center;"
                                onblur="DoBlur(this);" onfocus="DoFocus(this);" maxlength="2" value="0"
                                onkeydown="fnNumericvalidation(this);" />
                        </td>
                        <td class="Label" style="width: 1%;" align="center">
                            <input id="txtJan" type="text" class="inputText" style="width: 28px;text-align: center;"
                                onblur="DoBlur(this);" onfocus="DoFocus(this);" maxlength="2" value="0"
                                onkeydown="fnNumericvalidation(this);" />
                        </td>
                        <td class="Label" style="width: 1%;" align="center">
                            <input id="txtFeb" type="text" class="inputText" style="width: 28px;text-align: center;"
                                onblur="DoBlur(this);" onfocus="DoFocus(this);" maxlength="2" value="0"
                                onkeydown="fnNumericvalidation(this);" />
                        </td>
                        <td class="Label" style="width: 1%;" align="center">
                            <input id="txtMar" type="text" class="inputText" style="width: 28px;text-align: center;"
                                onblur="DoBlur(this);" onfocus="DoFocus(this);" maxlength="2" value="0"
                                onkeydown="fnNumericvalidation(this);" />
                        </td>
                        <td class="Label" style="width: 1%;" align="center">
                            <input id="txtApr" type="text" class="inputText" style="width: 28px;text-align: center;"
                                onblur="DoBlur(this);" onfocus="DoFocus(this);" maxlength="2" value="0"
                                onkeydown="fnNumericvalidation(this);" />
                        </td>
                        <td class="Label" style="width: 1%;" align="center">
                            <input id="txtMay" type="text" class="inputText" style="width: 28px;text-align: center;"
                                onblur="DoBlur(this);" onfocus="DoFocus(this);" maxlength="2" value="0"
                                onkeydown="fnNumericvalidation(this);" />
                        </td>
                        <td class="Label" style="width: 1%;" align="center">
                            <input id="txtTotal" type="text" class="inputText" style="width: 35px;text-align: center;"
                                onblur="DoBlur(this);" onfocus="DoFocus(this);" maxlength="3" disabled="disabled"
                                value="0" onkeydown="fnNumericvalidation(this);" />
                        </td>
                    </tr>
                    </table>--%>
                    <table class="data-table" style="width:100%;font-family:Book;display: none;">
                        <tr>
                            <td align="center">
                                <button class="btn btn-primary" id="btnsubmit" value="Submit" type="button"
                                    onclick="fninsertcourse();">Submit</button>
                                <button class="btn btn-success" id="btnupdate" value="Update" type="button"
                                    onclick="fninsertcourse();">Update</button>

                                <button name="reset" class="btn btn-danger" id="btnclear" value="Clear" type="button"
                                    onclick="OnRadioClick(rbtnew);">Clear</button>
                                <button name="button" class="btn btn-primary" value="Exit" id="btnexit" type="button"
                                    onclick="window.location='../Home/HomeDashboard'">Exit</button>
                            </td>
                        </tr>
                    </table>

                    <div>
                        <table id="autocompleteTable" class="table table-condensed table-bordered data-table"
                            align="center" style="width:30%; font-family:Book Antiqua">

                            <tr style="color:Blue">


                                <td align="center" style="width: 10%; color:Blue; font-weight:bold;">
                                    <b>MONTH</b>
                                </td>

                                <td align="center" style="width: 10%; color:Blue; font-weight:bold;">
                                    <b>WORKING DAYS</b>
                                </td>


                            </tr>
                        </table>

                    </div>
            </div>

            <div class="form" id="select_month_count">
                <table id="tbl_select_month_count" class="table table-condensed table-bordered data-table"
                    align="center" style="width:40%; font-family:Book Antiqua">

                    <tr style="color:Blue">


                        <td align="center" style="width: 10%; color:Blue; font-weight:bold;">
                            <b>EXAM</b>
                        </td>

                        <td align="center" style="width: 10%; color:Blue; font-weight:bold;">
                            <b>DISPLAY MONTH COUNT</b>
                        </td>

                        <td align="center" style="width: 20%; color:Blue; font-weight:bold;">
                            <b>MONTHS</b>
                        </td>

                    </tr>
                </table>

            </div>
            <div id="headernameofresult" style=" font-family:Book Antiqua">
                <table id="tblheadernameofresult" class="table table-condensed table-bordered data-table" align="center"
                    style="width:70%; font-family:Book Antiqua">
                    <tr>
                        <td align="center" style="width: 30%; color:Blue; font-weight:bold;">
                            <b>EXAM</b>
                        </td>
                        <td align="center" style="width: 50%; color:Blue; font-weight:bold;">
                            <b>DISPLAY CONTAINT </b>
                        </td>
                    </tr>
                </table>
            </div>
            <div align="center" id="logo_header" style=" font-family:Book Antiqua; background-color:Gray">
                <input type="checkbox" id="HEADER" name="vehicle1" value="Bike">
                <label for="HEADER"> HEADER </label>
                <input type="checkbox" id="LOGO" name="vehicle2" value="Car">
                <label for="LOGO"> LOGO</label>
                <input type="checkbox" id="ADDRESS" name="vehicle2" value="Car">
                <label for="ADDRESS"> ADDRESS</label>
                <input type="checkbox" id="BARCODE" name="vehicle2" value="Car">
                <label for="BARCODE"> BARCODE</label>
                <input type="checkbox" id="WATERMARK" name="vehicle2" value="Car">
                <label for="BARCODE"> WATER MARK</label>
                <input type="checkbox" id="LAYOUT" name="vehicle2" value="Car">
                <label for="BARCODE"> BORDER</label>
                <input class="button" id="btnupdate" value="UPDATE" type="button" onclick="update_logo_header();" />



                <br />
            </div>
            <div id="exammaster" style=" font-family:Book Antiqua">
                <table id="Table2" class="table table-condensed table-bordered data-table" align="center"
                    style="width:70%; font-family:Book Antiqua; display:none; ">
                    <%-- <tr>
                        <td align="center" style="width: 30%; color:Blue; font-weight:bold;">
                            <b>EXAM</b>
                        </td>
                        <td align="center" style="width: 50%; color:Blue; font-weight:bold;">
                            <input id="text_exam_name" type="text" class="inputText"
                                style="width: 100%;text-align: center;" />
                        </td>
                        <td align="center" style="width: 10%; color:Blue; font-weight:bold;">
                            <b>EXAM ID</b>
                        </td>
                        <td align="center" style="width: 10%; color:Blue; font-weight:bold;">
                            <input id="text1" type="text" class="inputText" style="width: 100%;text-align: center;" />
                        </td>
                        </tr>
                        <tr>
                            <td colspan="4" style="text-align: center;">
                                <button class="btn btn-primary" id="bt_exam" value="Submit" type="button"
                                    onclick="fninsert_exammaster();">Submit</button>
                            </td>
                        </tr>--%>

                </table>
                <table id="tbl_exam_master" class="table table-condensed table-bordered data-table" align="center"
                    style="width:40%; font-family:Book Antiqua">
                    <tr>
                        <td align="center" style="width: 30%; color:Blue; font-weight:bold;">
                            <b>EXAM </b>
                        </td>
                        <td align="center" style="width: 50%; color:Blue; font-weight:bold;">
                            <b>EXAM NAME </b>
                        </td>
                    </tr>
                </table>

            </div>
            <table id="bottam_signature" class="table table-condensed table-bordered data-table" align="center"
                style="width:80%; display: none; font-family:Book Antiqua">
                <tr>
                    <td align="center" style="width: 15%; color:Blue; font-weight:bold;">
                        <b>EXAM </b>
                    </td>
                    <td align="center" style="width: 20%; color:Blue; font-weight:bold;">
                        <b>FIRST HEADER</b>
                    </td>
                    <td align="center" style="width: 20%; color:Blue; font-weight:bold;">
                        <b>SECOND HEADER</b>
                    </td>
                    <%--<button class="btn btn-primary" id="Button2" value="Submit" type="button"
                        onclick="replce();">replace</button>--%>
                        <td align="center" style="width: 20%; color:Blue; font-weight:bold;">
                            <b>THIRD HEADER</b>

                        </td>
                        <td align="center" style="width: 15%; color:Blue; font-weight:bold;">
                            <b>UPDATE </b>
                        </td>
                </tr>
            </table>
            <table id="tbl_month" class="table table-condensed table-bordered data-table" align="center"
                style="width:35%; display: none; font-family:Book Antiqua">
                <tr>
                    <td align="center" style="width: 15%; color:Blue; font-weight:bold;">
                        <b>MONTH </b>
                    </td>
                    <td align="center" style="width: 20%; color:Blue; font-weight:bold;">
                        <b>SQUENCE</b>
                    </td>


                </tr>
            </table>
            <div align="center">
                <table id="tbl_standard_sqnc" class="table table-condensed table-bordered data-table" align="center"
                    style="width:35%; display: none; font-family:Book Antiqua">
                    <tr>
                        <td align="center" style="width: 15%; color:Blue; font-weight:bold;">
                            <b>STANDARD </b>
                        </td>
                        <td align="center" style="width: 20%; color:Blue; font-weight:bold;">
                            <b>SQUENCE</b>
                        </td>


                    </tr>
                </table>
                <button class="btn btn-primary" id="Button1" value="Submit" type="button"
                    onclick=fninsert_standardseqnc_(); style="display: none;">Submit</button>
            </div>
            <div align="center">
                <table id="tbl_stnd" class="table table-condensed table-bordered data-table" align="center"
                    style="width:20%; display: none; font-family:Book Antiqua">
                    <tr>
                        <%--<td class="Label" align="right">Standard&nbsp;&nbsp</td>--%>
                            <td>

                                <select id="Select1" style="width: 200px;" name="D1" class="form-control input-sm">
                                    <option value="0">Select Standard</option>
                                </select>
                            </td>
                    </tr>

                </table>
            </div>
            <div align="center">
                <table id="suject_list" class="table table-condensed table-bordered data-table" align="center"
                    style="width:60%; display: none; font-family:Book Antiqua">
                    <tr>
                        <td>
                        </td>
                        <td align="center" style="width: 30%; color:Blue; font-weight:bold;">
                            <b>SUBJECT </b>
                        </td>
                        <%-- <td align="center" style="width: 20%; color:Blue; font-weight:bold;">
                            <b>GROUP ID</b></td>--%>
                            <td align="center" style="width: 20%; color:Blue; font-weight:bold;">
                                <b>GROUP</b>
                            </td>


                    </tr>
                </table>
            </div>
            <div align="center" id="div_forgrade" style="display: none;">

                <div align="center">
                    <br />
                    <%--<label>STANDARD</label>--%>
                        <select id="ddl_class" style="width: 200px;" name="D1" class="form-control input-sm">
                            <option value="0">Select STANDARD</option>
                        </select>
                        <br />
                </div>
                <table id="suject_list_grade" class="table table-condensed table-bordered data-table" align="center"
                    style="width:60%; display: none; font-family:Book Antiqua">




                </table>
            </div>
            <div align="center" id="examheadermaster">
                <br />
                <label style="color:Tomato;">MANAGE EVALUATION HEADS</label><br />
                <select id="ddl_class_exammaster" style="width: 200px;color: blue;" name="D1"
                    class="form-control input-sm" ddlbox">
                    <option value="0">Select Standard</option>
                </select>
                <br />
            </div>
            <div align="center">
                <br />
                <table id="test_namemaster" class="table table-condensed table-bordered data-table" align="center"
                    style="width:60%;  font-family:Book Antiqua">

                </table>
                <table id="singdata" class="table table-condensed table-bordered data-table" align="center"
                    style="width:60%;  font-family:Book Antiqua">

                </table>
                <div id="testheadertransfer" style="display:none;">
                    <table class="table table-condensed table-bordered data-table" align="center"
                        style="width:60%;  font-family:Book Antiqua">
                        <tr class="header">
                            <td colspan="2" align="center">
                                <b> TEST HEADER TRANSFER TO STANDARD
                                </b>
                            </td>
                        </tr>
                        <tr>
                            <td class="Label" align="center"> <label>STANDARD FROM</label> &nbsp;&nbsp</td>


                            <td class="Label" align="center"> <label>STANDARD TO</label> &nbsp;&nbsp</td>

                        </tr>
                        <tr>

                            <td align="center">
                                <select id="ddl_class_testheader" style="width: 150px;" name="D1"
                                    class="form-control input-sm">
                                    <option value="0">Select</option>
                                </select>
                            </td>


                            <td align="center">
                                <select id="ddl_class_non_testheader" style="width: 150px;" name="D1"
                                    class="form-control input-sm">
                                    <option value="0">Select</option>
                                </select>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <button class="btn btn-primary" id="Button2" value="Submit" type="button"
                                    onclick=fntrnasfertestheader();>Submit</button>
                            </td>
                        </tr>
                    </table>

                </div>
            </div>


            <div align="center" id="displinemaster" style="display: none;">
            </div>
            <div align="center" id="teacher_reamrkmaster" style="display: none;">
            </div>
            <div align="center" id="wait_" style="display: none;">
                <div style="text-align: center; width:31%; vertical-align: middle; font-family: Verdana; color: Blue;
                position: absolute; top: 30%; height:35%; left: 56%; margin-left: 103px; font-size: small;
                background-color: #fefefe" id="dvProgress" runat="server">
                    <img src="../images/4V0b.gif" style="vertical-align: middle" alt="Processing" />
                </div>
            </div>

            <div align="center" id="wait" style="display: none;">
                <div style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="Div2" runat="server">
                    <img src="../img/loading_wait.gif" width="420" height="200" alt="Processing" />

                </div>
            </div>


            <div>
                <%-- <input type="file" id="uploadFile" accept="image/*" />
                <input type="button" id="uploadBtn" value="Upload" />
                <p id="status"></p>
            </div>--%>


            <div id="Examwait">
                <div class="modal-content">
                    <!-- Loader -->
                    <div class="loader-container">
                        <div class="loader">

                        </div>
                    </div>

                    <div id="textexam">
                        0%
                    </div>
                </div>
            </div>

            <div id="Examwait1">
                <div class="modal-content1">
                    <div class="modal-header">
                        <h2>Select Report Layout</h2>
                        <button type="button" class="close-modal" onclick="closeExamwait1()"
                            title="Close">&times;</button>
                    </div>
                    <div class="modal-body-flex">
                        <div class="modal-left">
                            <div class="dropdown1">
                                <div class="dropdown-btn1" onclick="toggleDropdown()">
                                    <span>Select a layout template</span>
                                    <i class="fa fa-chevron-down"></i>
                                </div>
                                <div class="dropdown-content1" id="dropdownList">
                                    <div style="padding: 20px; text-align: center;">
                                        <i class="fa fa-spinner fa-spin"></i> Loading layouts...
                                    </div>
                                </div>
                            </div>

                            <div class="upload-section">
                                <p class="preview-label" style="margin-bottom: 10px; text-align: left;">Or upload custom
                                    layout:</p>
                                <input type="file" id="layoutUploadInput" style="display: none;"
                                    onchange="handleLayoutUpload(this)" accept="image/*">
                                <button type="button" class="upload-btn"
                                    onclick="document.getElementById('layoutUploadInput').click()">
                                    <i class="fa fa-cloud-upload-alt"></i> Upload New Layout
                                </button>
                                <div id="layoutUploadStatus"></div>
                            </div>
                        </div>
                        <div class="modal-right">
                            <div class="preview-container">
                                <span class="preview-label">LIVE PREVIEW</span>
                                <div class="preview-box">
                                    <img id="sideImagePreview" src="" style="display: none;" alt="Preview">
                                    <div id="previewPlaceholder"
                                        style="color: rgba(255,255,255,0.2); text-align: center;">
                                        <i class="fa fa-image fa-3x" style="margin-bottom: 15px; display: block;"></i>
                                        Select a layout to see preview
                                    </div>
                                </div>
                                <div class="edit-form-container" id="layoutEditForm">
                                    <div class="edit-form-row">
                                        <label>Round Value:</label>
                                        <input type="number" id="inputRound" class="edit-input" placeholder="0">
                                    </div>
                                    <div class="edit-form-row">
                                        <label>Border Value:</label>
                                        <input type="number" id="inputBorder" class="edit-input" placeholder="0">
                                    </div>
                                    <div class="form-actions">
                                        <button type="button" class="prem-btn save-btn" onclick="saveLayoutChanges()">
                                            <i class="fa fa-check"></i> Save
                                        </button>
                                        <button type="button" class="prem-btn cancel-btn" onclick="cancelLayoutEdit()">
                                            <i class="fa fa-times"></i> Cancel
                                        </button>
                                    </div>
                                </div>

                                <div class="preview-actions" id="layoutActionButtons">
                                    <button type="button" class="prem-btn edit-prem" onclick="handlePreviewEdit()">
                                        <i class="fa fa-pencil"></i> Edit
                                    </button>
                                    <button type="button" class="prem-btn delete-prem" onclick="handlePreviewDelete()">
                                        <i class="fa fa-trash"></i> Delete
                                    </button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>



    </asp:Content>