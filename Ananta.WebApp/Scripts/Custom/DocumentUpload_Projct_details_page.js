$(document).ready(function () {
        $('#DocumentuploadBox #btnUploadDocumemnt').click(function () {
            $(this).html("Please wait <img src='/Theme/Images/loader.svg' height='20'/>")
            $(this).attr("disabled", "disabled");
            var $this = $(this);
            if (window.FormData !== undefined) {
                if ($("#DocumentuploadBox #DocumentTypeID").val() != "" && $("#DocumentuploadBox #file").get(0).files.length != 0 && $("#DocumentuploadBox #UserId").val() != "") {


                    var fileUpload = $("#DocumentuploadBox #file").get(0);
                    var files = fileUpload.files;
                    var fileData = new FormData();
                    fileData.append(files[0].name, files[0]);
                    // Adding one more key to FormData object
                    fileData.append('DocumentTypeID', $("#DocumentuploadBox #DocumentTypeID").val());
                    fileData.append('UserId', $("#DocumentuploadBox #UserId").val());

                    $.ajax({
                        url: '@Model.ActionURL',
                        type: "POST",
                        data: fileData,
                        processData: false,
                        contentType: false,
                        success: function (result) {
                            //console.log(result);
                            if (result != "0") {
                                $("#DocumentuploadBox #upladdoc .dataTables_empty").parent().remove();
                                $("#DocumentuploadBox #upladdoc tbody").append("<tr data-id=" + result.ID + "><td>" + $("#DocumentuploadBox #DocumentTypeID option:selected").text() + "</td><td>" + result.CreatedOn + "</td><td><a href='" + result.Name + "' download>" + result.OriginalFileName + "</a></td><td><button type='button'class='btn btnDeleteDocument btn-danger btn-bl'>Delete</button></td></tr>")
                                $("#DocumentuploadBox #file").val('');
                                if ($("#CreateDocumentUpload").length != 0) {
                                    var olddata = ($("#CreateDocumentUpload")).val() != "" ? $("#CreateDocumentUpload").val().split('#') : [];
                                    olddata.push(result.ID);
                                    $("#CreateDocumentUpload").val(olddata.join('#'))
                                    
                                }
                                Notify.alert("Document Uploaded Successfully");
                            }
                            else {
                                Notify.alert("Please Select Document Type");
                            }
                            $("#DocumentuploadBox #DocumentTypeID").val('');
                            $($this).html("Add")
                            $($this).removeAttr("disabled", "disabled");
                        },
                        error: function (err) {
                            Notify.alert(err.statusText);
                            $($this).html("Add")
                            $($this).removeAttr("disabled", "disabled");
                        }
                    });
                }
                else {
                    Notify.alert("Please Select Document Type and upload file");
                    $($this).html("Add")
                    $($this).removeAttr("disabled", "disabled");
                }
            } else {
                Notify.alert("FormData is not supported.");
                $($this).html("Add")
                $($this).removeAttr("disabled", "disabled");
            }
        });
        $(document).on("click", "#DocumentuploadBox .btnDeleteDocument", function () {
            var conf = confirm("Are you Sure?")
            if (conf) {
        $(this).html("Please wait <img src='/Theme/Images/loader.svg' height='20'/>")
            $(this).attr("disabled", "disabled");
            var $this2 = $(this);

                if (window.FormData !== undefined) {

                    var fileData = new FormData();
                    var did = $(this).parents("tr").data("id");
                    fileData.append('DocumentID', did);
                    fileData.append('Tablename', "@Model.Tablename");
                    var $this = $(this);
                    $.ajax({
        url: '/DocumentUpload/DeleteDocument',
                        type: "POST",
                        data: fileData,
                        processData: false,
                        contentType: false,
                        success: function (result) {
                            if (result == "1") {
        $($this2).parents("tr").remove();
                                if ($("#CreateDocumentUpload").length != 0) {
                                    var olddata = ($("#CreateDocumentUpload")).val() != "" ? $("#CreateDocumentUpload").val().split('#') : [];
                                    olddata.splice(olddata.indexOf(""+did+""),1);
                                    //console.log(olddata);
                                    $("#CreateDocumentUpload").val(olddata.join('#'))
                                }
                            }
                            $($this2).html("Delete")
                            $($this2).removeAttr("disabled", "disabled");
                        },
                        error: function (err) {
                            Notify.alert(err.statusText);
                            $($this2).html("Delete")
                            $($this2).removeAttr("disabled", "disabled");
                        }
                    });
                } else {
                    Notify.alert("FormData is not supported.");
                     $($this2).html("Delete")
                     $($this2).removeAttr("disabled", "disabled");
                }
            }
        });
    })
