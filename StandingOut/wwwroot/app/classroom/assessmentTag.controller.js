(function () {
    angular.module('standingOut.controllers').controller('AssessmentTagController',
        ['$scope', '$rootScope', '$log', '$sce', 'close', 'ModalService', 'SessionDocumentsService', 'classSessionId', 'currentFolder', 'fileName', 'fileId', 
            function ($scope, $rootScope, $log, $sce, close, ModalService, SessionDocumentsService, classSessionId, currentFolder, fileName, fileId,) {
                $scope.classSessionId = classSessionId;
                $scope.currentFolder = currentFolder;
                $scope.fileId = fileId;
                $scope.tutorUserId = $rootScope.tutorUserId;
                $scope.assessment = {
                    documentTitle: fileName,
                    courseCode: '',
                    moduleLeader: $rootScope.currentUserName,
                    sharedDate: new Date(),
                    completionDate: ''
                };

                $scope.submitted = false;
                $scope.init = function () {
                };

                $scope.submitAssessment = function () {
                    $scope.submitted = true;
                    if (!$scope.assessment.documentTitle || !$scope.assessment.courseCode || !$scope.assessment.completionDate) {
                        return;
                    }

                    SessionDocumentsService.addAssessmentTag(
                        { classSessionId: $scope.classSessionId },
                        {
                            classSessionId: $scope.classSessionId,
                            TutorUserId: $scope.tutorUserId,
                            FileId: $scope.fileId,
                            FolderName: $scope.currentFolder,
                            DocumentTitle: $scope.assessment.documentTitle,
                            CourseCode: $scope.assessment.courseCode,
                            ModuleLeader: $scope.assessment.moduleLeader,
                            SharedDate: $scope.assessment.sharedDate,
                            CompletionDate: $scope.assessment.completionDate,
                        }, function (success) {
                            toastr.clear();
                            toastr.success('Assessment tag added successfully.');
                            close(success);
                        }, function (err) {
                            toastr.clear();
                            toastr.error('Assessment tag  couldn\'t be added.');
                        });
                };

                $scope.cancel = function (result = 'Cancel') {
                    close(result);
                };

                $scope.init();
            }
        ]);
})();