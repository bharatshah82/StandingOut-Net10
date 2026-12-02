(function () {
    angular.module('standingOut.controllers').controller('WhiteboardImportModalController',
        ['$scope', '$log', '$sce', 'close', 'ModalService', 'SessionWhiteBoardsService', 'fileType', 'isGoogleLesson','isInLiveMode',
            function ($scope, $log, $sce, close, ModalService, SessionWhiteBoardsService, fileType, isGoogleLesson, isInLiveMode) {
                $scope.fileType = fileType;
                $scope.isGoogleLesson = isGoogleLesson;
                $scope.isInLiveMode = isInLiveMode;
                $scope.cancel = function () {
                    close($scope.result, 100);
                };

                $scope.init = function () {

                };

                $scope.setFiles = function (files) {
                    if (files.length > 0) {
                        $scope.validateFiles({ file: files[0] });
                    }
                };
                
                $scope.getFileFrom = function (typeval) {
                    debugger;
                    if (typeval == 0)
                    {
                       /* $('.upload-widget').trigger('click');*/
                        $("#dvLocal").show();
                    }
                    else
                    {   
                        close("Drive", 100);
                        $("#dvLocal").hide();
                    }

                };

                //$scope.validateFiles = function (data) {
                //    console.log(data, 'ss');
                //    var fileSize = +data.file.size / +1024;
                //    var maxSize = 2000;//2000kb 


                //    if ((data.file.type == 'application/pdf' || data.file.type == 'image/png' || data.file.type == 'image/jpeg' || data.file.type == 'image/jpg' || data.file.type == 'image/bmp') && fileSize <= maxSize) {
                //        close(data, 100);
                //    }
                //    else {
                //        toastr.clear();

                //        if (fileSize > maxSize) {
                //            toastr.error('Sorry! This picture file is too large. Images should be less than 2mb to add to the whiteboard.');
                //        } else {
                //            toastr.error('File type not supported (Supported - png, jpeg, bmp, pdf)');
                //        }                        
                //    }
                //};

                //$scope.validateFiles = function (data) {
                //    debugger;
                //    var fileSize = +data.file.size / +1024;
                //    var maxSize = 5000;//2000kb 

                //    if ($scope.fileType == 'img') {
                //        if ((data.file.type == 'image/png' || data.file.type == 'image/jpeg' || data.file.type == 'image/jpg' || data.file.type == 'image/bmp') && fileSize <= maxSize) {
                //            close(data, 100);
                //        }
                //        else {

                //            toastr.clear();
                //            if (fileSize > maxSize) {
                //                toastr.error('Sorry! This picture file is too large. Images should be less than 5mb to add to the whiteboard.');
                //            } else {
                //                toastr.error('File type supported (Supported - png, jpeg, bmp)');
                //            }
                //        }
                //    }
                //    else {

                //        if ((data.file.type == 'application/pdf') && fileSize <= maxSize) {
                //            close(data, 100);
                //        }
                //        else {
                //            toastr.clear();
                //            if (fileSize > maxSize) {
                //                toastr.error('Sorry! This pdf file is too large. Pdf should be less than 5mb to add to the whiteboard.');
                //            } else {
                //                toastr.error('File type supported (Supported -  pdf)');
                //            }
                //        }
                //    }

                //};

                $scope.validateFiles = function (data) {
                   
                    var fileSize = +data.file.size / +1024;
                    var maxSize = 5000;//2000kb 
                    debugger;

                    if (((data.file.type == 'application/pdf' && !$scope.isInLiveMode) || data.file.type == 'image/png' || data.file.type == 'image/jpeg' || data.file.type == 'image/jpg' || data.file.type == 'image/bmp') && fileSize <= maxSize) {
                        close(data, 100);
                    }
                    else {
                        toastr.clear();

                        if (fileSize > maxSize) {
                            toastr.error('Sorry! This picture file is too large. Images should be less than 2mb to add to the whiteboard.');
                        } else {
                            if ($scope.isInLiveMode) {
                                toastr.error('File type not supported (Supported - png, jpeg, bmp)');
                            }
                            else {
                                toastr.error('File type not supported (Supported - png, jpeg, bmp, pdf)');
                            }
                        }
                    }
                };



                $scope.init();
            }
        ]);
})();