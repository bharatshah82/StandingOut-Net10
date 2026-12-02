(function () {
    angular.module('standingOut.controllers').controller('EnterClassroomModalController',
        ['$scope', '$rootScope', '$timeout', 'ClassroomSessionsService',
            function ($scope, $rootScope, $timeout, ClassroomSessionsService) {
                $scope.classSessionId = classSessionId;
                $rootScope.sessionEnded = sessionEnded;
                $scope.entered = false;
                $scope.timeCheck = false;
                $rootScope.liveViewData = null;
                $rootScope.isOneToOne = false;
                $scope.init = function () {
                    if ($rootScope.sessionEnded) {
                        $timeout(function () {
                            $scope.timeCheck = true;
                        }, 1000);
                    }
                    else {
                        ClassroomSessionsService.getAndCheckOne2OneLession({ classSessionId: $scope.classSessionId }, function (success) {
                            if (success.isOneToOne) {
                                $rootScope.liveViewData = success;
                                $rootScope.isOneToOne = true;
                            }
                            $scope.timeCheck = true;
                        });
                    }
                };




                // The purpose of this modal is to trigger a click from the user
                // The reason for wanting this is that, video and audio may not be played until a user has interacted with a page
                $scope.enter = function () {
                    //check if lesson started and is one to one lesson then start live for both tutor and student
                    if ($rootScope.liveViewData != null && $rootScope.liveViewData.isLessonEnded == false && $rootScope.liveViewData.isOneToOne) {
                        setTimeout(function () { 
                        if (currentUserType == 'Tutor' && !$rootScope.isLiveMode) {
                            $rootScope.one2OneSessionStart($rootScope.liveViewData.studentUserId);
                        }
                        else if (currentUserType == 'Student' && !$rootScope.isInLiveMode) {
                            $rootScope.getEventHistory($rootScope.liveViewData.studentUserId);
                             $rootScope.One2OneLiveMode('START', $rootScope.liveViewData.studentUserId);
                            }
                        }, 1000)
                    }
                    else {
                        $("#tool_0_Whiteboard").trigger("click");
                        $("#chatInstanceButton_0").trigger("click");
                    }
                    // This is picked up by the webcam modal and will trigger a join room
                    
                    if ($rootScope.sessionEnded == false) {
                        $rootScope.$broadcast('entryComplete');
                    }
                    $scope.entered = true;
                    $(".displayToolHtml").show();

                };
            

                $scope.init();
            }
        ]);
})();