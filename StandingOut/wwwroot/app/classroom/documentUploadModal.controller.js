(function () {
    angular.module('standingOut.controllers').controller('DocumentUploadModalController',
        ['$scope', '$rootScope', '$log', '$sce', 'close', 'ModalService', 'classSessionId', 'currentFolder', 'names', 'folderId', 'isMaster', 'chooseFileActive', 'fileIds', 'toggleStart', 'studentFolderId', 'SessionDocumentsService',
            function ($scope, $rootScope, $log, $sce, close, ModalService, classSessionId, currentFolder, names, folderId, isMaster, chooseFileActive, fileIds, toggleStart, studentFolderId, SessionDocumentsService) {
                $scope.classSessionId = classSessionId;
                $scope.currentFolder = currentFolder;
                $scope.sessionAttendees = [];
                $scope.fileToUpload = undefined;
                $scope.chooseFileActive = chooseFileActive;
                $scope.toggleStart = toggleStart;
                $scope.shareAll = toggleStart;
                $scope.readAll = toggleStart;
                $scope.writeAll = toggleStart;
                $scope.fileIds = fileIds == undefined ? [] : fileIds;
                $scope.names = names == undefined ? '' : names;
                $scope.isMaster = isMaster;
                $scope.folderId = folderId;
                $scope.result = false;
                $scope.hasJustUploaded = false;
                $scope.studentFolderId = studentFolderId;
                $scope.showPopup = false;

                $scope.cancel = function () {
                    $scope.closePopup($scope.hasJustUploaded);
                };

                $scope.init = function () {
                    $scope.getAttendees();
                };

                $scope.tempHidePopup = function () {
                    $scope.showPopup = false;
                };
                $scope.tempShowPopup = function () {
                    $scope.showPopup = true;
                };
                
                $scope.getAttendees = function () {
                    if ($scope.isMaster) {
                        SessionDocumentsService.getMasterFilePermission({ classSessionId: $scope.classSessionId, fileId: $scope.fileIds.length > 0 ? $scope.fileIds[0] : 'New' }, function (success) {
                            $scope.sessionAttendees = success;
                            for (var i = 0; i < $scope.sessionAttendees.length; i++) {

                                // Disable Share if already shared from API
                                $scope.sessionAttendees[i].disableShare = $scope.sessionAttendees[i].isShared === true;
                            }
                            
                            $scope.shareAll = $scope.sessionAttendees.filter(x => x.sessionAttendeeId).every(x => x.isShared);
                            $scope.readAll = $scope.sessionAttendees.filter(x => x.sessionAttendeeId).every(x => x.isReadable);
                            $scope.writeAll = $scope.sessionAttendees.filter(x => x.sessionAttendeeId).every(x => x.isWriteable);
                            $scope.tempShowPopup();
                        }, function (err) {
                            toastr.clear();
                            toastr.error('There was an error fetching students');
                            close($scope.result);
                        });
                    }

                    else if (!chooseFileActive) {
                        SessionDocumentsService.getPermissions({ classSessionId: $scope.classSessionId, fileId: $scope.fileIds[0], folderId: studentFolderId }, function (success) {
                            $scope.sessionAttendees = success;
                            for (var i = 0; i < $scope.sessionAttendees.length; i++) {

                                // Disable Share if already shared from API
                                $scope.sessionAttendees[i].disableShare = $scope.sessionAttendees[i].isShared === true;
                            }
                            $scope.readAll = $scope.sessionAttendees.filter(x => x.sessionAttendeeId).every(x => x.isReadable);
                            $scope.writeAll = $scope.sessionAttendees.filter(x => x.sessionAttendeeId).every(x => x.isWriteable);
                            $scope.tempShowPopup();
                        }, function (err) {
                            toastr.clear();
                            toastr.error('There was an error fetching permissions');
                            close($scope.result);
                        });
                    }
                    else {
                        $scope.tempShowPopup();
                    }

                };

                $scope.embelishAttendees = function () {
                    for (var i = 0; i < $scope.sessionAttendees.length; i++) {
                        $scope.sessionAttendees[i].isReadable = $scope.toggleStart;
                        $scope.sessionAttendees[i].isWriteable = $scope.toggleStart;
                        $scope.sessionAttendees[i].isShared = $scope.toggleStart;
                    }
                };

                $scope.setFiles = function (files) {
                    if (files.length > 0) {
                        $scope.files = files;

                        $scope.toUpload = $scope.files.length;
                        $scope.uploaded = 0;

                        $scope.performUploads();
                    }
                };

                $scope.performUploads = function () {
                    $scope.tempHidePopup();
                    for (var i = 0; i < $scope.files.length; i++) {
                        var data = { file: $scope.files[i] };
                        $scope.performUpload(data);
                    }
                };

                $scope.performUpload = function (data) {
                    SessionDocumentsService.uploadFromClassroom(data, $scope.classSessionId, $scope.folderId, function (success) {
                        $scope.fileIds.push(success);
                        if ($scope.names == '') {
                            $scope.names = data.file.name;
                        }
                        else {
                            $scope.names = $scope.names + ', ' + data.file.name;
                        }
                        $scope.incrementUpload();
                    }, function (err) {
                        toastr.clear();
                        toastr.error(($scope.fileIds.length > 1 ? 'The files were' : 'This file was') + ' not uploaded successfully.');
                        $scope.closePopup(false);
                    });
                };

                $scope.incrementUpload = function () {
                    $scope.uploaded++;

                    if ($scope.uploaded >= $scope.toUpload) {
                        toastr.clear();
                        toastr.success(($scope.fileIds.length > 1 ? 'The files were' : 'This file was') + ' uploaded successfully.');
                        if ($scope.isMaster) {
                            $scope.uploaded = 0;
                            if ($scope.names.length > 100) {
                                $scope.names = $scope.names.substring(0, 99) + '...';
                            }
                            $scope.chooseFileActive = false;
                            $scope.hasJustUploaded = true;
                            $scope.result = true;
                            $scope.tempShowPopup();
                        }
                        else if ($scope.fileIds.length == 1) {
                            SessionDocumentsService.getPermissions({ classSessionId: $scope.classSessionId, fileId: $scope.fileIds[0], folderId: studentFolderId }, function (success) {
                                $scope.sessionAttendees = success;
                                $scope.embelishAttendees();
                                $scope.uploaded = 0;
                                if ($scope.names.length > 100) {
                                    $scope.names = $scope.names.substring(0, 99) + '...';
                                }
                                $scope.chooseFileActive = false;
                                $scope.hasJustUploaded = true;
                                $scope.result = true;
                                $scope.tempShowPopup();
                            }, function (err) {
                                $scope.closePopup(true);
                            });
                        }
                        else {
                            $scope.closePopup(true);
                        }
                    }
                };


                $scope.setShare = function () {
                    if ($scope.shareAll) {
                        for (var i = 0; i < $scope.sessionAttendees.length; i++) {
                            if ($scope.sessionAttendees[i].disableShare) {
                                $scope.sessionAttendees[i].isWriteable = true;
                            }
                            $scope.sessionAttendees[i].isShared = true;
                            $scope.sessionAttendees[i].isReadable = true;
                            $scope.sessionAttendees[i].isWriteable = true;

                        }
                    }
                    else {
                        for (var i = 0; i < $scope.sessionAttendees.length; i++) {
                            if ($scope.sessionAttendees[i].disableShare) {
                                $scope.sessionAttendees[i].isWriteable = false;
                                continue;
                            }
                            $scope.sessionAttendees[i].isShared = false;
                            $scope.sessionAttendees[i].isReadable = false;
                            $scope.sessionAttendees[i].isWriteable = false;

                        }

                    }

                    
                    $scope.readAll = $scope.sessionAttendees.filter(x => x.sessionAttendeeId).every(x => x.isReadable);
                    $scope.writeAll = $scope.sessionAttendees.filter(x => x.sessionAttendeeId).every(x => x.isWriteable);
                };
               
                $scope.setWrite = function () {
                    if ($scope.writeAll) {
                        for (var i = 0; i < $scope.sessionAttendees.length; i++) {
                            if ($scope.sessionAttendees[i].disableShare) {
                                $scope.sessionAttendees[i].isWriteable = true;
                                continue;
                            }
                            else {
                                $scope.sessionAttendees[i].isShared = true;
                                $scope.sessionAttendees[i].isReadable = true;
                                $scope.sessionAttendees[i].isWriteable = true;
                            }
                        }
                    }
                    else {
                        for (var i = 0; i < $scope.sessionAttendees.length; i++) {
                            if ($scope.sessionAttendees[i].disableShare) {
                                $scope.sessionAttendees[i].isWriteable = false;
                                continue;
                            }
                            else {
                                $scope.sessionAttendees[i].isWriteable = false;
                            }
                            
                        }
                    }
                    $scope.shareAll = true;
                    $scope.readAll = true;
                    
                };

                $scope.shareChanged = function (index) {
                    var attendee = $scope.sessionAttendees[index];
                    // Share disabled → don't allow changing Share
                    if (attendee.disableShare) {
                        return;
                    }

                    if (attendee.isShared) {
                        attendee.isReadable = true;
                        attendee.isWriteable = true;
                    }
                    else {

                        attendee.isReadable = false;
                        attendee.isWriteable = false;
                    }
                    $scope.shareAll = $scope.sessionAttendees.filter(x => x.sessionAttendeeId).every(x => x.isShared);
                    $scope.readAll = $scope.sessionAttendees.filter(x => x.sessionAttendeeId).every(x => x.isReadable);
                    $scope.writeAll = $scope.sessionAttendees.filter(x => x.sessionAttendeeId).every(x => x.isWriteable);

                };
               
                $scope.writeChanged = function (index) {
                    var attendee = $scope.sessionAttendees[index];
                    if ($scope.sessionAttendees[index].isWriteable)
                    {
                        $scope.sessionAttendees[index].isReadable = true;
                        $scope.sessionAttendees[index].isShared = true;
                    }
                    $scope.writeAll = $scope.sessionAttendees.filter(x => x.sessionAttendeeId).every(x => x.isWriteable);
                };
               
               


                $scope.shareAndCopyMasterFile = function () {
                    // Checks any are shared and sends request if one is found
                    for (var i = 0; i < $scope.sessionAttendees.length; i++) {
                        if ($scope.sessionAttendees[i].isShared) {
                            $scope.sessionAttendees[i].isReadable = true;
                            
                        }
                        if ($scope.sessionAttendees[i].folderName == null) {
                            $scope.sessionAttendees[i].folderName = $scope.currentFolder;
                        }
                    }
                    toastr.info('Starting file share... This can take a moment');
                    SessionDocumentsService.shareAndCopyMasterFile(
                        { classSessionId: $scope.classSessionId },
                        { FileIds: $scope.fileIds, SessionAttendees: $scope.sessionAttendees }, function (success) {
                        toastr.clear();
                        toastr.success(($scope.fileIds.length > 1 ? 'The files were' : 'This file was') + ' shared successfully.');
                    }, function (err) {
                        toastr.clear();
                        toastr.error(($scope.fileIds.length > 1 ? 'The files were' : 'This file was') + ' not shared successfully.');
                    });
                    $scope.closePopup($scope.result);
                };

                $scope.permissions = function () {

                    //This code written by bharat because we need all file bydefault read permission if already shared to student
                    for (var i = 0; i < $scope.sessionAttendees.length; i++) {
                        $scope.sessionAttendees[i].isReadable = true;
                        if ($scope.sessionAttendees[i].folderName == null) {
                            $scope.sessionAttendees[i].folderName = $scope.currentFolder;
                        }
                    }


                    SessionDocumentsService.updatePermissions(
                        { classSessionId: $scope.classSessionId },
                        { FileIds: $scope.fileIds, SessionAttendees: $scope.sessionAttendees }, function (success) {
                            toastr.clear();
                            toastr.success('File permissions updated.');
                        }, function (err) {
                            toastr.clear();
                            toastr.error('File permissions couldn\'t be updated.');
                        });
                    $scope.closePopup($scope.result);
                };

                $scope.closePopup = function (result) {
                    close(result);
                };

                $scope.init();
            }
        ]);
})();