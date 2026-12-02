(function () {
    angular.module('standingOut.controllers').controller('FileController',
        ['$scope', '$rootScope', '$timeout', '$sce', 'SessionDocumentsService', 'ModalService', 'ClassroomSessionsService', 'DeleteService',
            function ($scope, $rootScope, $timeout, $sce, SessionDocumentsService, ModalService, ClassroomSessionsService, DeleteService) {
                $scope.classSessionId = classSessionId;
                $scope.currentFolder = "Master";
                $scope.assessments = [];
                $scope.assessmentTag = [];
                $scope.files = [];
                $scope.depth = [];
                $scope.depthNames = ['Class Folder'];
                $scope.selectedDocument = null;
                $scope.parentFolder = undefined;
                $scope.navigationRunning = true;
                $scope.isTutor = isTutor == 'True' ? true : false;
                $scope.myStudentFolderId = studentFolderId;
                $scope.uploadToStudentFolderId = null;
                $scope.pageNumber = 1;
                $scope.nextPage = undefined;
                $scope.previousPages = [];
                $scope.disallowUploadIn = [];
                $scope.studentFolders = [];
                $scope.studentIds = [];
                $scope.masterFolderId = undefined;
                $scope.sharedFolderId = undefined;
                $scope.studentFolderId = undefined;
                $scope.currentFolderId = undefined;
                $scope.tutorFolderId = undefined;
                $scope.mySelectedFileTitle = undefined;
                $scope.depth[$scope.depth.length - 1] = undefined;
                $scope.selectedUserType = '';
                $scope.selectedFolderId = undefined;
                $scope.showBreadcrumbs = false;
                $scope.showNavigationTab = true;
                $scope.hideNavigationUpButton = true;
                $scope.chromeWarning = true;

                //USE $ROOTSCOPE IN THESE SUB CONTROLLERS TO AVOID SCOPE ISSUES WITH THE VIEWS

                $scope.init = function (paneId, toolBar, callbackSuccess, callbackFail, studentId = null, sharedFolder = false) {
                    $scope.paneId = paneId;
                    $scope.loader = document.getElementById('loader_' + $scope.paneId);
                    $scope.showLoader();
                    $scope.toolBar = false;
                    $scope.depthNames = ['Class Folder'];
                    $scope.selectedDocument = null;
                    $scope.parentFolder = undefined;
                    $scope.navigationRunning = true;
                    $scope.pageNumber = 1;
                    $scope.nextPage = undefined;
                    $scope.previousPages = [];
                    //studentId = studentId == null && $rootScope.liveViewUserId != undefined ? $rootScope.liveViewUserId : null;
                    if (studentId == null && $rootScope.liveViewUserId != undefined) {
                        studentId = $rootScope.liveViewUserId;
                    }

                    SessionDocumentsService.getForClassroom({ classSessionId: $scope.classSessionId, studentId: studentId, sharedFolder: sharedFolder }, function (success) {
                        $scope.files = success.files;

                        $scope.getAssessment();
                        $scope.getAssessmentTags();
                        $scope.applyAssessmentTags();

                        $scope.disallowUploadIn = success.disallowUploadIn;
                        $scope.studentFolders = success.studentFolders;
                        $scope.studentIds = success.studentIds;
                        $scope.studentFolderId = success.studentFolderId;
                        $scope.uploadToStudentFolderId = success.liveViewUploadFolderId;
                        $scope.masterFolderId = success.masterFolderId;
                        $scope.sharedFolderId = success.sharedFolderId;
                        $scope.tutorFolderId = success.tutorFolderId
                        $scope.currentFolderId = success.currentFolderId;

                        if (studentId != null || sharedFolder == true) {
                            if (!$rootScope.isLiveMode || !$rootScope.isInLiveMode) {
                                $scope.depth = [success.rootFolderId, success.studentFolderId, success.currentFolderId];
                                $scope.depthNames.push('Student Folders');
                                $scope.depthNames.push(sharedFolder == true ? 'Shared' : 'Student');
                                $scope.parentFolder = $scope.depth[$scope.depth.length - 2];
                            }
                        }
                        else {
                            if (success.rootFolderId !== undefined && success.rootFolderId != null) {
                                $scope.depth = [success.rootFolderId];
                                //if (!$scope.isTutor) {
                                //    $rootScope.setEventHistory("RootFolderId", success.rootFolderId, $scope.$index);
                                //}
                            }
                            else if (success.files[0] !== undefined && success.files[0].parents != null && success.files[0].parents[0] !== undefined) {
                                $scope.depth = [success.files[0].parents[0]];
                            }
                        }
                        $scope.openFolder(studentId, sharedFolder);
                        $scope.resetPagination(success.nextPageToken);
                        $scope.navigationRunning = false;
                        $scope.hideLoader();

                        // Checks in for any awaited commands
                        $rootScope.$broadcast('awaitedCommand', { paneId: $scope.paneId });

                        if (callbackSuccess != undefined) {
                            callbackSuccess();

                        }
                    },
                        function (err) {
                            $scope.navigationRunning = false;
                            $scope.hideLoader();

                            if (callbackFail != undefined) {
                                callbackFail();
                            }
                        });


                };



                $scope.showLoader = function () {
                    $scope.loader.style.display = 'block';
                };
                $scope.hideLoader = function () {
                    $scope.loader.style.display = 'none';
                };

                $scope.isChrome = function () {
                    return 'chrome' in window && window.navigator.userAgent.indexOf("Edg/") == -1;
                };

                $scope.$on('toggleToolbar', function (event, data) {
                    if ($scope.paneId == data.paneId) {
                        $scope.toolBar = data.toolBar;
                    }
                });


                /*************** TUTOR SEND START ***************/

                $scope.$on('openMainFolder', function (event, data) {
                    // This check ensures the correct file controller instance performs the instruction
                    if (data.paneId == $scope.paneId) {
                        $scope.init($scope.paneId, $scope.toolBar, null, null, data.userId);
                    }
                });

                $scope.$on('openSharedFolder', function (event, data) {
                    // This check ensures the correct file controller instance performs the instruction
                    if (data.paneId == $scope.paneId) {
                        $scope.init($scope.paneId, $scope.toolBar, null, null, data.userId, true);
                    }
                });

                /*************** TUTOR SEND END ***************/


                $scope.$on('filePermissionsChange', function (event, data) {
                    for (var i = 0; i < data.length; i++) {
                        if ($scope.selectedDocument != null && $scope.selectedDocument.includes('/d/' + data[i] + '/edit')) {
                            var tempDoc = $scope.selectedDocument;
                            $timeout(function () {
                                $scope.$apply(function () {
                                    $scope.selectedDocument = null;
                                });
                            });
                            $timeout(function () {
                                $scope.$apply(function () {
                                    $scope.selectedDocument = tempDoc;
                                });
                            }, 50);

                        }
                    }
                });

                $scope.inMaster = function () {
                    if ($scope.depth[$scope.depth.length - 1] == $scope.masterFolderId) {
                        return true;
                    }
                    return false;
                };


                $scope.uploadDisabled = function () {

                    /*console.log($scope.currentFolderId, $scope.myStudentFolderId , $scope.isTutor);*/

                    if ($scope.currentFolderId == $scope.myStudentFolderId && $scope.isTutor == false) {
                        return false;
                    }
                    //else if ($scope.depth.length == 1) {
                    //    return true;
                    //}
                    else {
                        for (var i = 0; i < $scope.disallowUploadIn.length; i++) {
                            if ($scope.disallowUploadIn[i] == $scope.depth[$scope.depth.length - 1]) {
                                return true;
                            }
                        }
                    }
                    return false;
                };
                $scope.studentUpload = function (folderId) {
                    //let uploadfolderid = $scope.uploadToStudentFolderId;
                    //alert('MasterStudentDirectoryId:- ' + folderId)
                    //alert('SharedStudentDirectory:- '+uploadfolderid)
                    var studentFolderId = null;
                    $scope.showLoader();
                    ModalService.showModal({
                        templateUrl: '/app/classroom/documentUploadModal.html',
                        controller: 'DocumentUploadModalController',
                        inputs: {
                            classSessionId: $scope.classSessionId,
                            currentFolder: $scope.currentFolder,
                            names: '',
                            folderId: folderId,
                            isMaster: false,
                            chooseFileActive: true,
                            fileIds: [],
                            toggleStart: false,
                            studentFolderId: studentFolderId
                        }
                    }).then(function (modal) {
                        modal.close.then(function (result) {
                            if (result == true) {
                                $scope.navigateSame();
                                $rootScope.studentRequest('RefereshFile', null)
                            }
                            else {
                                $scope.hideLoader();
                            }
                        });
                    });
                }
                $scope.upload = function () {
                    var studentFolderId = null;
                    if ($rootScope.isLiveMode) {

                        let uploadfolderid = $scope.uploadToStudentFolderId;
                        if ($scope.depth[$scope.depth.length - 1] != null) {
                            uploadfolderid = $scope.depth[$scope.depth.length - 1]
                        }
                        $scope.showLoader();
                        ModalService.showModal({
                            templateUrl: '/app/classroom/documentUploadModal.html',
                            controller: 'DocumentUploadModalController',
                            inputs: {
                                classSessionId: $scope.classSessionId,
                                currentFolder: $scope.currentFolder,
                                names: '',
                                folderId: uploadfolderid,
                                isMaster: $scope.inMaster(),
                                chooseFileActive: true,
                                fileIds: [],
                                toggleStart: false,
                                studentFolderId: studentFolderId
                            }
                        }).then(function (modal) {
                            modal.close.then(function (result) {
                                if (result == true) {
                                    $scope.navigateSame();
                                }
                                else {
                                    $scope.hideLoader();
                                }
                            });
                        });
                    }
                    else {
                        $scope.depth.forEach(function (level) {
                            $scope.studentFolders.forEach(function (studentFolder) {
                                if (studentFolder == level) {
                                    studentFolderId = studentFolder;
                                }
                            });
                        });
                        $scope.showLoader();
                        ModalService.showModal({
                            templateUrl: '/app/classroom/documentUploadModal.html',
                            controller: 'DocumentUploadModalController',
                            inputs: {
                                classSessionId: $scope.classSessionId,
                                currentFolder: $scope.currentFolder,
                                names: '',
                                folderId: $scope.depth[$scope.depth.length - 1],
                                isMaster: $scope.inMaster(),
                                chooseFileActive: true,
                                fileIds: [],
                                toggleStart: false,
                                studentFolderId: studentFolderId
                            }
                        }).then(function (modal) {
                            modal.close.then(function (result) {
                                if (result == true) {
                                    $scope.navigateSame();
                                }
                                else {
                                    $scope.hideLoader();
                                }
                            });
                        });
                    }
                };

                $scope.newFile = function (fileType) {
                    let uploadfolderid = null;
                    if ($rootScope.isLiveMode) {

                        uploadfolderid = $scope.uploadToStudentFolderId;
                        if ($scope.depth[$scope.depth.length - 1] != null) {
                            uploadfolderid = $scope.depth[$scope.depth.length - 1]
                        }
                    }
                    else {

                        if ($scope.isTutor) {
                            uploadfolderid = $scope.depth[$scope.depth.length - 1];
                        }
                        else {
                            uploadfolderid = $scope.myStudentFolderId
                        }
                    }
                    $scope.showLoader();
                    ModalService.showModal({
                        templateUrl: '/app/classroom/newFileModal.html',
                        controller: 'NewFileModalController',
                        inputs: {
                            classSessionId: $scope.classSessionId,
                            folderId: uploadfolderid,
                            fileType: fileType
                        }
                    }).then(function (modal) {
                        modal.close.then(function (result) {

                            if (result.status == true) {
                                if ($rootScope.isLiveMode) {
                                    let item = {
                                        id: result.id,
                                        name: result.name
                                    }
                                    //console.log($scope.myStudentFolderId);
                                    //$scope.permissionsSingle(item);



                                    $scope.showLoader();
                                    ModalService.showModal({
                                        templateUrl: '/app/classroom/documentUploadModal.html',
                                        controller: 'DocumentUploadModalController',
                                        inputs: {
                                            classSessionId: $scope.classSessionId,
                                            currentFolder: $scope.currentFolder,
                                            names: item.name,
                                            folderId: $scope.depth[$scope.depth.length - 1],
                                            isMaster: $scope.inMaster(),
                                            chooseFileActive: false,
                                            fileIds: [item.id],
                                            toggleStart: false,
                                            studentFolderId: null
                                        }
                                    }).then(function (modal) {
                                        modal.close.then(function (result) {
                                            $scope.hideLoader();
                                        });
                                    });




                                }
                                $scope.navigateSame();
                            }
                            else {
                                $scope.hideLoader();
                            }
                        });
                    });
                };

                $scope.getDownloadUrl = function (item) {
                    var url = '';
                    if (item.mimeType != "application/vnd.google-apps.spreadsheet" && item.mimeType != "application/vnd.google-apps.document" &&
                        item.mimeType != "application/vnd.google-apps.presentation" && item.mimeType != "application/vnd.google-apps.folder" &&
                        item.mimeType != "application/vnd.openxmlformats-officedocument.wordprocessingml.document" &&
                        item.mimeType != "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" &&
                        item.mimeType != "application/vnd.openxmlformats-officedocument.presentationml.presentation") {
                        url = item.webContentLink;
                    }

                    return url;
                };

                $scope.isFolder = function (mimeType) {
                    if (mimeType == "application/vnd.google-apps.folder") {
                        return true;
                    }
                    return false;

                };

                $scope.trust = function (link) {
                    return $sce.trustAsResourceUrl(link);
                };

                $scope.whiteboardAvailable = function (mimeType) {
                    return mimeType == "application/pdf" || mimeType == "image/png" || mimeType == "image/jpg" || mimeType == "image/jpeg" || mimeType == "image/bmp";
                };

                $scope.downloadAvailable = function (mimeType) {

                    if (mimeType != "application/vnd.google-apps.folder" && mimeType != "application/vnd.google-apps.spreadsheet" &&
                        mimeType != "application/vnd.google-apps.document" && mimeType != "application/vnd.google-apps.presentation") {
                        return true;
                    }

                    return false;
                };

                $scope.openAvailable = function (mimeType) {

                    if (mimeType != "application/vnd.google-apps.spreadsheet" &&
                        mimeType != "application/vnd.google-apps.document" && mimeType != "application/vnd.google-apps.presentation" &&
                        mimeType != "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" &&
                        mimeType != "application/vnd.openxmlformats-officedocument.wordprocessingml.document" &&
                        mimeType != "application/vnd.openxmlformats-officedocument.presentationml.presentation") {
                        return false;
                    }

                    return true;
                };

                $rootScope.openStudentRequestFileInWhiteboard = function (item) {
                    $scope.openInWhiteboard(item);
                }

                // For importing a file into a whiteboard from google drive
                $scope.openInWhiteboard = function (item) {

                    if (!$rootScope.isInLiveMode) {
                        // First we check this file is of the correct type again
                        if ($scope.whiteboardAvailable(item.mimeType)) {
                            // Then we send a message to perform this (first goes to header to check for showing whiteboards, then to whiteboard)
                            $scope.showLoader();
                            /*$rootScope.$broadcast("WhiteboardAvailableForImportFromFile", { fileId: item.id });*/
                            $rootScope.$broadcast("WhiteboardAvailableForImportFromFile", { fileId: item.id, fileType: item.fileExtension });
                        }
                    }
                    else if ($rootScope.isInLiveMode && $rootScope.currentUserType == 'Student') {
                        if ($scope.whiteboardAvailable(item.mimeType)) {
                            $rootScope.studentRequest('OpenInWhiteboard', { fileId: item.id, fileType: item.fileExtension, mimeType: item.mimeType })
                            toastr.clear();
                            toastr.success('Tutor is loading document');
                        }
                    }
                };

                // The whitebaord import completed successfully or unsuccessfully - either way hide the loader
                $scope.$on("WhiteboardAvailableForImportResponse", function (event, data) {
                    $scope.hideLoader();
                });

                //webtech open
                $scope.redirectMainFiles = function (id, userType) {
                    debugger;
                    $scope.selectedUserType = userType;
                    $('.uploadNshare_' + $scope.paneId).attr('src', '/images/panel-icons/files/preview-gallery-share-with-class-off.png');
                    $('.groupDocuments_' + $scope.paneId).attr('src', '/images/panel-icons/files/preview-gallery-group-shared-off.png');
                    $('.personalFiles_' + $scope.paneId).attr('src', '/images/panel-icons/files/preview-gallery-tutor-files-off.png');
                    $('.studentsFiles_' + $scope.paneId).attr('src', '/images/panel-icons/files/preview-gallery-live-view-off.png');
                    $scope.depth.length = 1;
                    $scope.depthNames = ['Class Folder'];
                    if (userType == 'masterFolder') {
                        $scope.currentFolder = 'Master';
                        $scope.showBreadcrumbs = false;
                        $scope.mySelectedFileTitle = 'Upload & Share documents with students';
                        $('.uploadNshare_' + $scope.paneId).attr('src', '/images/panel-icons/files/preview-gallery-share-with-class-on.png');
                        if ($scope.isTutor) {
                            $rootScope.setEventHistory("RootFolderId", $scope.$index + "1", $scope.$index);
                        }
                    }
                    if (userType == 'sharedFolder') {
                        $scope.currentFolder = 'Shared';
                        $scope.showBreadcrumbs = false;
                        $scope.mySelectedFileTitle = 'Share collaborative Group documents';
                        $('.groupDocuments_' + $scope.paneId).attr('src', '/images/panel-icons/files/preview-gallery-group-shared-on.png');
                        if ($scope.isTutor) {
                            $rootScope.setEventHistory("RootFolderId", $scope.$index + "2", $scope.$index);
                        }
                    }
                    if (userType == 'tutorFolder') {
                        $scope.currentFolder = 'Tutor';
                        $scope.showBreadcrumbs = false;
                        $scope.mySelectedFileTitle = 'Tutors personal files';
                        $('.personalFiles_' + $scope.paneId).attr('src', '/images/panel-icons/files/preview-gallery-tutor-files-on.png');
                        if ($scope.isTutor) {
                            $rootScope.setEventHistory("RootFolderId", $scope.$index + "3", $scope.$index);
                        }
                    }
                    if (userType == 'allStudents') {
                        $scope.currentFolder = 'StudentMaster';
                        $scope.showBreadcrumbs = false;
                        $scope.mySelectedFileTitle = 'Live view & collaborate on Student Files';
                        $('.studentsFiles_' + $scope.paneId).attr('src', '/images/panel-icons/files/preview-gallery-live-view-on.png');
                        if ($scope.isTutor) {
                            $rootScope.setEventHistory("RootFolderId", $scope.$index + "4", $scope.$index);
                        }
                    }

                    $scope.depth[$scope.depth.length - 1] = id;
                    $scope.selectedFolderId = id;

                    $('.mainFilePage_' + $scope.paneId).hide();
                    $('.innerFilePages_' + $scope.paneId).show();
                    $scope.navigationRunning = true;
                    $scope.showLoader();
                    if (id != null) {
                        SessionDocumentsService.getForClassroomByFolderDown({ classSessionId: $scope.classSessionId, folderId: id }, function (success) {
                            $scope.files = success.files;
                            $scope.applyAssessmentTags()
                            if (userType == 'allStudents') {
                                var tempFiles = [];
                                $.each($scope.files, function (key, value) {
                                    if (value['id'] != $scope.masterFolderId && value['id'] != $scope.sharedFolderId) {
                                        tempFiles.push(value);
                                    }
                                });
                                $scope.files = tempFiles;
                            }

                            $scope.resetPagination(success.nextPageToken);
                            $scope.navigationRunning = false;
                            $scope.hideLoader();
                            $scope.currentFolderId = id;
                            $scope.openFile();
                        }, function (err) {
                            $scope.navigationRunning = false;
                            $scope.hideLoader();
                        });
                    }
                    else {
                        $scope.openFile();
                        $scope.navigationRunning = false;
                        $scope.hideLoader();
                    }
                };

                $scope.open = function (item) {
                    debugger;
                    //to hide and show breadcurmbs
                    $scope.showBreadcrumbs = true;
                    let mode = "preview"
                    if (!$scope.isTutor) {
                        mode = $scope.assessments.some(asses => asses.assessmentFileId == item.id && asses.assessmentStatus != "Pending") ? "preview" : "edit";
                    }
                    else {
                        mode = "edit"
                    }
                    var url = '';

                    if (item.mimeType == "application/vnd.google-apps.folder") {
                        $rootScope.setEventHistory("ChildFolderId", item.id, $scope.$index);
                        if ($rootScope.isLiveMode) {
                            $scope.hideNavigationUpButton = false;
                        }
                        $scope.navigateDown(item.id, item.name);
                    }
                    else {

                        if (item.mimeType == "application/vnd.google-apps.spreadsheet" || item.mimeType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet") {
                            $scope.isTutor = false;
                            url = `https://docs.google.com/spreadsheets/d/${item.id}/${mode}`;
                            $rootScope.setEventHistory("FileId", item.id, $scope.$index);
                        }
                        else if (item.mimeType == "application/vnd.google-apps.document" || item.mimeType == "application/vnd.openxmlformats-officedocument.wordprocessingml.document") {
                            $scope.isTutor = false;
                            url = `https://docs.google.com/document/d/${item.id}/${mode}`;
                            $rootScope.setEventHistory("FileId", item.id, $scope.$index);
                        }
                        else if (item.mimeType == "application/vnd.google-apps.presentation" || item.mimeType == "application/vnd.openxmlformats-officedocument.presentationml.presentation") {
                            $scope.isTutor = false;
                            url = `https://docs.google.com/presentation/d/${item.id}/${mode}`;
                            $rootScope.setEventHistory("FileId", item.id, $scope.$index);
                        }
                        else {
                            url = item.webContentLink;
                        }

                        $scope.selectedDocument = url;

                        if ($scope.isChrome() && $scope.chromeWarning) {
                            toastr.info('It looks like you\'re on Chrome. If you can\'t access a file you may be logged into the browser as another user!');
                            $scope.chromeWarning = false;
                        }
                    }

                    return url;
                };

                $scope.openPopUp = function (item) {

                    let mode = $scope.assessments.some(asses => asses.assessmentFileId == item.id) ? "preview" : "edit";
                    var url = '';

                    if (item.mimeType == "application/vnd.google-apps.spreadsheet" || item.mimeType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet") {
                        url = `https://docs.google.com/spreadsheets/d/${item.id}/${mode}`;
                        //$rootScope.setEventHistory("PopUpFileId", item.id, $scope.$index);
                    }
                    else if (item.mimeType == "application/vnd.google-apps.document" || item.mimeType == "application/vnd.openxmlformats-officedocument.wordprocessingml.document") {
                        url = `https://docs.google.com/document/d/${item.id}/${mode}`;
                        //$rootScope.setEventHistory("PopUpFileId", item.id, $scope.$index);
                    }
                    else if (item.mimeType == "application/vnd.google-apps.presentation" || item.mimeType == "application/vnd.openxmlformats-officedocument.presentationml.presentation") {
                        url = `https://docs.google.com/presentation/d/${item.id}/${mode}`;
                        //$rootScope.setEventHistory("PopUpFileId", item.id, $scope.$index);
                    }

                    if ($scope.isChrome() && $scope.chromeWarning) {
                        toastr.info('It looks like you\'re on Chrome. If you can\'t access a file you may be logged into the browser as another user!');
                        $scope.chromeWarning = false;
                    }

                    if (url != '') {
                        $scope.showLoader();
                        $rootScope.setEventHistory("PopUpFileId", item.id, $scope.$index);
                        ModalService.showModal({
                            templateUrl: '/app/classroom/documentModal.html',
                            controller: 'DocumentModalController',
                            inputs: {
                                documentUrl: url
                            }
                        }).then(function (modal) {
                            modal.close.then(function (result) {
                                $rootScope.setEventHistory("PopUpFileId", "close", $scope.$index);
                                $scope.hideLoader();
                            });
                        });
                    }
                };

                $scope.permissionsSingleMaster = function (item) {
                    $scope.showLoader();
                    ModalService.showModal({
                        templateUrl: '/app/classroom/documentUploadModal.html',
                        controller: 'DocumentUploadModalController',
                        inputs: {
                            classSessionId: $scope.classSessionId,
                            currentFolder: $scope.currentFolder,
                            names: item.name,
                            folderId: $scope.depth[$scope.depth.length - 1],
                            isMaster: $scope.inMaster(),
                            chooseFileActive: false,
                            fileIds: [item.id],
                            toggleStart: false,
                            studentFolderId: null,

                        }
                    }).then(function (modal) {
                        modal.close.then(function (result) {
                            $scope.hideLoader();
                        });
                    });
                };

                $scope.permissionsSingle = function (item) {

                    var studentFolderId = null;
                    $scope.depth.forEach(function (level) {
                        $scope.studentFolders.forEach(function (studentFolder) {
                            if (studentFolder == level) {
                                studentFolderId = studentFolder;
                            }
                        });
                    });
                    $scope.showLoader();
                    ModalService.showModal({
                        templateUrl: '/app/classroom/documentUploadModal.html',
                        controller: 'DocumentUploadModalController',
                        inputs: {
                            classSessionId: $scope.classSessionId,
                            currentFolder: $scope.currentFolder,
                            names: item.name,
                            //folderId: $scope.depth[$scope.depth.length - 1],
                            folderId: $scope.depth[$scope.depth.length - 1],
                            isMaster: $scope.inMaster(),
                            chooseFileActive: false,
                            fileIds: [item.id],
                            toggleStart: false,
                            studentFolderId: studentFolderId,
                        }
                    }).then(function (modal) {
                        modal.close.then(function (result) {
                            $scope.hideLoader();
                        });
                    });
                };

                $scope.$on('screenshotTaken', function () {
                    // ie if the save location is the current location
                    if ($scope.depth.length == 1) {
                        $scope.navigateSame();
                    }
                });

                $scope.resetPagination = function (nextPageToken) {
                    $scope.previousPages = [];
                    $scope.partResetPagination(nextPageToken);
                };

                $scope.partResetPagination = function (nextPageToken) {
                    $scope.pageNumber = 1;
                    if (nextPageToken !== undefined && nextPageToken != null) {
                        $scope.nextPage = nextPageToken;
                    }
                    else {
                        $scope.nextPage = undefined;
                    }
                };

                $scope.$on("refereshFile", function (event) {
                    $scope.refresh();
                });

                $scope.refresh = function () {
                    $scope.navigateSame(function () {
                        toastr.clear();
                        toastr.success('Page refreshed');
                    }, function () {
                        toastr.clear();
                        toastr.error('Refresh failed');
                    });
                    $scope.getAssessment();
                    $scope.applyAssessmentTags();
                };

                $scope.navigateToAllStudentsRoot = function () {
                    $scope.redirectMainFiles($scope.selectedFolderId, $scope.selectedUserType);
                }

                $scope.navigateSame = function (callbackSuccess, callbackFail) {
                    //webtech
                    debugger;
                    if (!$scope.isTutor) {
                        if (!$scope.navigationRunning) {
                            if ($scope.depth.length == 1) {
                                $scope.init($scope.paneId, $scope.toolBar, callbackSuccess, callbackFail);
                            }
                            else {
                                $scope.navigationRunning = true;
                                $scope.showLoader();

                                SessionDocumentsService.getForClassroomByFolderSame({ classSessionId: $scope.classSessionId, folderId: $scope.depth[$scope.depth.length - 1] }, function (success) {
                                    $scope.currentFolderId = $scope.depth[$scope.depth.length - 1];
                                    $scope.files = success.files;
                                    if (success.resetToRoot) {
                                        $scope.depth = [success.resetToFolder];
                                        $scope.depthNames = ['Class Folder'];
                                        $scope.parentFolder = undefined;
                                        $scope.resetPagination(success.nextPageToken);
                                    }
                                    else {
                                        $scope.partResetPagination(success.nextPageToken);
                                    }
                                    $scope.navigationRunning = false;
                                    $scope.hideLoader();

                                    if (callbackSuccess != undefined) {
                                        callbackSuccess();
                                    }
                                }, function (err) {
                                    $scope.navigationRunning = false;
                                    $scope.hideLoader();

                                    if (callbackSuccess != undefined) {
                                        callbackFail();
                                    }
                                });
                            }
                        }
                    }

                    if ($scope.selectedUserType == 'allStudents') {
                        $scope.redirectMainFiles($scope.depth[$scope.depth.length - 1], $scope.selectedUserType);
                    } else {
                        $scope.redirectMainFiles($scope.selectedFolderId, $scope.selectedUserType);
                    }
                    $scope.parentFolder = undefined;

                    return false;
                    //webtech
                };

                $scope.navigateDown = function (id, name) {
                    debugger;
                    if (!$scope.navigationRunning && $scope.depth[0] !== undefined && $scope.depth[$scope.depth.length - 1] != id && $scope.depthNames[$scope.depthNames.length - 1] != name)
                    {
                        $scope.navigationRunning = true;
                        $scope.showLoader();

                        $scope.depth.push(id);
                        if ($scope.depthNames[$scope.depthNames.length - 1] !== name) {
                            $scope.depthNames.push(name);
                        }

                        if ($scope.depth.length > 1) {
                            $scope.parentFolder = $scope.depth[$scope.depth.length - 2];
                        }
                        if (id != null) {

                            SessionDocumentsService.getForClassroomByFolderDown({ classSessionId: $scope.classSessionId, folderId: id }, function (success) {
                                $scope.files = success.files;
                                $scope.applyAssessmentTags();
                                $scope.resetPagination(success.nextPageToken);
                                $scope.navigationRunning = false;
                                $scope.hideLoader();
                                $scope.currentFolderId = id;
                                $scope.openFile();
                            }, function (err) {
                                $scope.navigationRunning = false;
                                $scope.hideLoader();
                            });
                        }
                        else {
                            $scope.openFile();
                            $scope.navigationRunning = false;
                            $scope.hideLoader();
                        }
                    }
                };

                $scope.navigateUpTo = function (index) {
                    debugger;
                    // Check that navigation isn't already running
                    if (!$scope.navigationRunning) {
                        // Ensure where we're navigating to exists
                        if ($scope.depth.length > index) {
                            // Set navigation running
                            $scope.navigationRunning = true;
                            $scope.showLoader();

                            // Get the files in this folder
                            SessionDocumentsService.getForClassroomByFolderUp({ classSessionId: $scope.classSessionId, folderId: $scope.depth[index] }, function (success) {
                                $scope.currentFolderId = $scope.depth[index];

                                // If the current position was not selected, remove the additional postitions
                                if ($scope.depth.length != index + 1) {
                                    $scope.depth.splice(index + 1, $scope.depth.length - (index + 1));
                                    $scope.depthNames.splice(index + 1, $scope.depthNames.length - (index + 1));
                                }

                                // Assign the parent, if there is one (Root folder parent is undefined)
                                if ($scope.depth.length > 1) {
                                    $scope.parentFolder = $scope.depth[index - 1];
                                }
                                else {
                                    $scope.parentFolder = undefined;
                                }

                                // Assign files
                                $scope.files = success.files;

                                // Reset pagination
                                $scope.resetPagination(success.nextPageToken);

                                // Stop navigation and hide loader
                                $scope.navigationRunning = false;
                                $scope.hideLoader();

                            }, function (err) {
                                // Stop navigation and hide loader
                                $scope.navigationRunning = false;
                                $scope.hideLoader();
                            });
                        }
                    }
                };

                $scope.navigateUp = function () {
                    debugger;
                    if (!$scope.navigationRunning && $scope.depth[0] !== undefined) {

                        if ($scope.depth.length <= 2) {
                            $rootScope.currentFolderId = undefined;
                            $rootScope.setEventHistory("ChildFolderId", "close", $scope.$index);
                            var idx = $rootScope.eventList.findIndex(function (elem) {
                                return elem.eventTitle == "ChildFolderId"
                            })
                            $rootScope.eventList.splice(idx, 1);

                            $scope.init($scope.paneId, $scope.toolBar);
                        }
                        else {
                            $scope.navigationRunning = true;
                            $scope.showLoader();
                            SessionDocumentsService.getForClassroomByFolderUp({ classSessionId: $scope.classSessionId, folderId: $scope.parentFolder }, function (success) {
                                $scope.currentFolderId = $scope.parentFolder;
                                $scope.files = success.files;
                                $scope.applyAssessmentTags();
                                // Checks if was reset to the root folder as the above folder could not be found
                                if (success.resetToRoot) {
                                    $scope.depth = [success.resetToFolder];
                                    $scope.depthNames = ['Class Folder'];
                                    $scope.parentFolder = undefined;
                                }
                                else {
                                    if ($scope.depth.length < 2) {
                                        $scope.parentFolder = undefined;
                                    }
                                    else if ($scope.depth[$scope.depth.length - 1] != $scope.parentFolder) {
                                        $scope.depth.pop();
                                        $scope.depthNames.pop();
                                        $scope.parentFolder = $scope.depth[$scope.depth.length - 2];
                                    }
                                }

                                $scope.resetPagination(success.nextPageToken);

                                $scope.navigationRunning = false;
                                $scope.hideLoader();

                            }, function (err) {
                                $scope.navigationRunning = false;
                                $scope.hideLoader();
                            });
                        }
                    }

                    if ($rootScope.isLiveMode) {
                        $scope.hideNavigationUpButton = true;
                    }
                };

                $scope.getNextPage = function () {
                    if (!$scope.navigationRunning) {
                        $scope.navigationRunning = true;
                        $scope.showLoader();
                        var data = { pageToken: $scope.nextPage };
                        SessionDocumentsService.postForClassroomByFolderPage({ classSessionId: $scope.classSessionId, folderId: $scope.depth[$scope.depth.length - 1] }, data, function (success) {

                            $scope.files = success.files;
                            $scope.getNextPage();
                            if (success.resetToRoot) {
                                $scope.depth = [success.resetToFolder];
                                $scope.depthNames = ['Class Folder'];
                                $scope.parentFolder = undefined;
                                $scope.resetPagination(success.nextPageToken);
                            } else {
                                $scope.nextPagination(success.nextPageToken);
                            }
                            $scope.navigationRunning = false;
                            $scope.hideLoader();
                        }, function (err) {
                            $scope.navigationRunning = false;
                            $scope.hideLoader();
                        });
                    }
                };

                $scope.nextPagination = function (nextPageToken) {
                    $scope.previousPages.push($scope.nextPage);
                    $scope.pageNumber = $scope.pageNumber + 1;
                    if (nextPageToken !== undefined && nextPageToken != null) {
                        $scope.nextPage = nextPageToken;
                    }
                    else {
                        $scope.nextPage = undefined;
                    }
                };

                $scope.getPreviousPage = function () {
                    if (!$scope.navigationRunning) {
                        if ($scope.pageNumber == 2 && $scope.depth.length == 1) {
                            $scope.init($scope.paneId, $scope.toolBar);
                        }
                        else {
                            $scope.navigationRunning = true;
                            $scope.showLoader();
                            var data = { pageToken: ($scope.previousPages.length > 1 ? $scope.previousPages[$scope.previousPages.length - 2] : '') };
                            SessionDocumentsService.postForClassroomByFolderPage({ classSessionId: $scope.classSessionId, folderId: $scope.depth[$scope.depth.length - 1] }, data, function (success) {

                                $scope.files = success.files;
                                $scope.applyAssessmentTags();
                                if (success.resetToRoot) {
                                    $scope.depth = [success.resetToFolder];
                                    $scope.depthNames = ['Class Folder'];
                                    $scope.parentFolder = undefined;
                                    $scope.resetPagination(success.nextPageToken);
                                } else {
                                    $scope.previousPagination(success.nextPageToken);
                                }
                                $scope.navigationRunning = false;
                                $scope.hideLoader();
                            }, function (err) {
                                $scope.navigationRunning = false;
                                $scope.hideLoader();
                            });
                        }
                    }
                };

                $scope.previousPagination = function (nextPageToken) {
                    if ($scope.previousPages.length > 0) {
                        $scope.nextPage = $scope.previousPages[$scope.previousPages.length - 1];
                        $scope.previousPages.pop();
                        $scope.pageNumber = $scope.pageNumber - 1;
                    }
                    else {
                        $scope.resetPagination(nextPageToken);
                    }
                };


                $scope.deleteDocument = function (item) {
                    DeleteService.confirm(function (result) {
                        if (result == true) {
                            $scope.navigationRunning = true;
                            $scope.showLoader();
                            SessionDocumentsService.deleteFromClassroom({ classSessionId: $scope.classSessionId, id: item.id },
                                function (success) {
                                    $scope.resetPagination(undefined);
                                    $scope.navigationRunning = false;
                                    $scope.navigateSame();
                                    $scope.hideLoader();
                                    toastr.clear();
                                    toastr.success('Delete successsful.');
                                },
                                function (error) {
                                    $scope.hideLoader();
                                    toastr.clear();
                                    toastr.error('Delete unsuccesssful.');
                                    $scope.navigationRunning = false;
                                }
                            );
                        }
                    }, function (err) {
                    });
                };

                $scope.close = function (indx) {
                    //console.log('mainFilePage_' + $scope.paneId);
                    //$('.mainFilePage_'+$scope.paneId).css('display', 'none');
                    if (currentUserType == 'Tutor' && !$rootScope.isLiveMode) {
                        $scope.isTutor = true;
                    }
                    else {
                        $scope.isTutor = false;
                    }

                    $scope.selectedDocument = null;

                    $rootScope.setEventHistory("FileId", "close", indx);
                    /*    $rootScope.setEventHistory("FileId", "close", $scope.paneId);*/

                };

                $scope.openFolder = function (studentId, sharedFolder) {
                    //liveview user code start
                    if ($rootScope.isLiveMode) {
                        debugger;
                        const rootFolderId = $rootScope.eventList.find(elem => elem.eventTitle == "RootFolderId" && elem.paneIndex == $scope.$index);
                        if (rootFolderId != undefined) {
                            setTimeout(function () {
                                $("#" + rootFolderId.eventValue).trigger("click");
                                const subFolderId = $rootScope.eventList.find(elem => elem.eventTitle == "ChildFolderId" && elem.paneIndex == $scope.$index);
                                if (subFolderId != undefined) {
                                    setTimeout(function () {
                                        const folderItem = $scope.files.find(elem => elem.id == subFolderId.eventValue);
                                        if (folderItem != undefined) {
                                            $scope.open(folderItem);
                                        }
                                    }, 2000);
                                }

                            }, 100);
                        }
                        else {
                            setTimeout(function () {
                                angular.element('.masterFolder_' + $scope.paneId).trigger('click');
                            }, 10);
                        }

                    }
                    else if ($rootScope.isInLiveMode) {
                        debugger;
                        const subFolderId = $rootScope.eventList.find(elem => elem.eventTitle == "ChildFolderId" && elem.paneIndex == $scope.$index);
                        if (subFolderId != undefined) {
                            const folderItem = $scope.files.find(elem => elem.id == subFolderId.eventValue);
                            if (folderItem != undefined) {
                                $scope.currentFolderId = $rootScope.currentFolderId;
                                $scope.depth[0] = null;
                                $scope.navigationRunning = false;
                                $scope.open(folderItem);
                            }
                        }
                        else {
                            $scope.myStudentFolderId = $scope.currentFolderId;
                            setTimeout(function () {
                                angular.element('.masterFolder_' + $scope.paneId).trigger('click');
                            }, 10);
                        }
                    } else {

                        if (studentId == null && sharedFolder == false) {
                            setTimeout(function () {
                                //alert('masterFolder')
                                $scope.redirectMainFiles($scope.masterFolderId, 'masterFolder')
                            }, 50);
                        } else if (sharedFolder == true) {
                            setTimeout(function () {
                                //alert('sharedFolder')
                                $scope.redirectMainFiles($scope.sharedFolderId, 'sharedFolder')
                            }, 50);
                        }
                        else if (studentId != null && sharedFolder == false) {
                            setTimeout(function () {
                                //alert('studentFolder')
                                $scope.redirectMainFiles($scope.studentFolderId, 'allStudents');
                            }, 50);

                        }

                    }








                    //const folderId = $rootScope.eventList.find(elem => elem.eventTitle == "FolderId" && elem.paneIndex == $scope.paneId);
                    //if (folderId != undefined) {

                    //    if ($scope.isTutor) {
                    //        setTimeout(function () { $("#" + folderId.eventValue).trigger("click"); }, 10);
                    //    }
                    //    else {
                    //        const folderItem = $scope.files.find(elem => elem.id == folderId.eventValue);
                    //        if (folderItem != undefined) {
                    //            $scope.currentFolderId = $rootScope.currentFolderId;
                    //            $scope.depth[0] = null;
                    //            $scope.navigationRunning = false;
                    //            $scope.open(folderItem);
                    //        }


                    //    }
                    //}
                    //else {
                    //    $scope.myStudentFolderId = $scope.currentFolderId;
                    //    setTimeout(function () {
                    //        angular.element('.masterFolder_' + $scope.paneId).trigger('click');
                    //    }, 10);
                    //}
                    //liveview user code start
                }
                $scope.openFile = function () {
                    //LiveView code
                    debugger;
                    if ($rootScope.isLiveMode || $rootScope.isInLiveMode) {
                        const fileId = $rootScope.eventList.find(elem => elem.eventTitle == "FileId" && elem.paneIndex == $scope.$index);
                        if (fileId != undefined) {
                            const fileItem = $scope.files.find(elem => elem.id == fileId.eventValue);
                            $scope.open(fileItem);
                        }
                        const popUpFileId = $rootScope.eventList.find(elem => elem.eventTitle == "PopUpFileId" && elem.paneIndex == $scope.$index);
                        if (popUpFileId != undefined) {
                            const fileItem = $scope.files.find(elem => elem.id == popUpFileId.eventValue);
                            $scope.openPopUp(fileItem);
                        }
                        else {
                            $(".mfp-close").trigger('click');
                        }
                    }

                }

                /* AssessmentTag and Assessment Method Start Here*/
                $scope.getAssessment = function () {
                    SessionDocumentsService.getAssessment({ classSessionId: $scope.classSessionId }, function (success) {
                        $scope.assessments = success || [];
                        $scope.prepareSubmittedDates();
                    });
                };
                $scope.getAssessmentTags = function () {
                    if ($scope.isTutor) {
                        SessionDocumentsService.getAssessmentTag({ classSessionId: $scope.classSessionId }, function (success) {
                            $scope.assessmentTag = success || [];
                            if (!$scope.files || !$scope.files.length) {
                                return;
                            }
                            var assessmentFileIds = {};
                            $scope.assessmentTag.forEach(function (tag) {
                                assessmentFileIds[tag.fileId] = true;
                            });
                            $scope.files.forEach(function (item) {
                                // Skip folders
                                if ($scope.isFolder(item.mimeType)) {
                                    item.isChecked = false;
                                    return;
                                }

                                // Tick checkbox if file id exists
                                item.isChecked = !!assessmentFileIds[item.id];

                                console.log(item.name, item.id, item.isChecked);
                            });
                        }
                        );
                    }
                };
                $scope.applyAssessmentTags = function () {

                    if (!$scope.assessmentTag.length || !$scope.files || !$scope.files.length) {
                        return;
                    }
                    if ($scope.inMaster() || $scope.currentFolder == "Master") {
                        var assessmentFileIds = {};

                        $scope.assessmentTag.forEach(function (tag) {
                            assessmentFileIds[tag.fileId] = true;
                        });

                        $scope.files.forEach(function (item) {
                            if ($scope.isFolder(item.mimeType)) {
                                item.isChecked = false;
                                return;
                            }
                            item.isChecked = !!assessmentFileIds[item.id];
                        });
                    }
                };

                $scope.getSubmittedDate = function (item) {
                    console.log("getSubmittedDate");
                    if (!$scope.assessments || $scope.assessments.length === 0 || !item) {
                        return false;
                    }

                    let assess = $scope.assessments.find(a => a.assessmentFileId == item.id);

                    if (!assess) {
                        assess = $scope.assessments.find(a => a.masterFileId == item.id);
                    }

                    if (!assess) {
                        return false;
                    }

                    if (assess.submittedDate) {
                        item.submittedDate = assess.submittedDate.split("T")[0].split("-").reverse().join(".");
                    }

                    if (assess.completionDate) {
                        item.completionDate = assess.completionDate.split("T")[0].split("-").reverse().join(".");
                    }

                    return !!(assess.submittedDate || assess.completionDate);
                };
                $scope.prepareSubmittedDates = function () {
                    if (!$scope.files || !$scope.assessments) {
                        return;
                    }

                    $scope.files.forEach(function (item) {
                        if ($scope.isFolder(item.mimeType)) {
                            return;
                        }

                        let assess = $scope.assessments.find(a => a.assessmentFileId == item.id);

                        if (!assess) {
                            assess = $scope.assessments.find(a => a.masterFileId == item.id);
                        }

                        if (!assess) {
                            return;
                        }

                        if (assess.submittedDate) {
                            item.submittedDate = assess.submittedDate.split("T")[0].split("-").reverse().join(".");
                        }

                        if (assess.completionDate) {
                            item.completionDate = assess.completionDate.split("T")[0].split("-").reverse().join(".");
                        }
                    });
                };
                //$scope.getSubmittedDate = function (item) {
                //    if ($scope.assessments.length == 0) return; 
                //    let assess = $scope.assessments.find(a => a.assessmentFileId == item.id);
                //    if (assess) {
                //        if (assess.submittedDate) {
                //            item.submittedDate = assess.submittedDate.split("T")[0].split("-").reverse().join(".");
                //        }
                //        if (assess.completionDate) {
                //            item.completionDate = assess.completionDate.split("T")[0].split("-").reverse().join(".");
                //        }
                //    }
                //    else {
                //        let assess = $scope.assessments.find(a => a.masterFileId == item.id);
                //        if (assess.completionDate) {
                //            item.completionDate = assess.completionDate.split("T")[0].split("-").reverse().join(".");
                //        }
                //    } 
                //    return item;
                //}
                $scope.onCheckboxChange = function (item) {
                    if (item.isChecked) {
                        $scope.showLoader();
                        ModalService.showModal({
                            templateUrl: '/app/classroom/assessmentTag.html',
                            controller: 'AssessmentTagController',
                            inputs: {
                                classSessionId: $scope.classSessionId,
                                currentFolder: $scope.currentFolder,
                                fileName: $scope.truncateFileName(item.name, true),
                                fileId: item.id,
                            }
                        }).then(function (modal) {
                            modal.close.then(function (result) {
                                if (result == 'Cancel') {
                                    item.isChecked = false;
                                }
                                else { $scope.getAssessmentTags() }
                                $scope.hideLoader();
                            });
                        });
                    }
                    else {
                        SessionDocumentsService.deleteAssessmentTag({ classSessionId: $scope.classSessionId, fileId: item.id },
                            function (success) {
                                if (success) {
                                    item.isChecked = false;
                                    toastr.success('Assessment tag deleted');
                                    $scope.getAssessmentTags();
                                }
                                else {
                                    item.isChecked = true;
                                    toastr.error('Assessment tag delete failed');
                                }
                            });
                    }
                }
                $scope.truncateFileName = function (fileName, removeExtension) {

                    if (!fileName) return '';
                    var limit = 40;
                    var lastDotIndex = fileName.lastIndexOf('.');

                    // No extension found
                    if (lastDotIndex === -1) {
                        return fileName.length > limit ? fileName.substring(0, limit) + '...' : fileName;
                    }
                    var name = fileName.substring(0, lastDotIndex);
                    var extension = fileName.substring(lastDotIndex);

                    // Remove extension if requested
                    var finalText = removeExtension ? name : fileName;

                    // Truncate
                    if (removeExtension) {
                        return name.length > limit ? name.substring(0, limit) + '...' : name;
                    }

                    return name.length > limit ? name.substring(0, limit) + '...' + extension : fileName;
                };
                $scope.getAssessmentInfo = function (item) {
                    if ($scope.inMaster() || $scope.currentFolder == "Master") {
                        let assess = $scope.assessments.find(a => a.masterFileId == item.id);
                        console.log(assess);
                    }
                }
            }
        ]);
})();