(function () {
    angular.module('standingOut.controllers').controller('LmsController',
        ['$scope', '$rootScope', 'SessionMediasService', '$sce', 'ModalService', 'DeleteService',
            function ($scope, $rootScope, SessionMediasService, $sce, ModalService, DeleteService) {

                $scope.classSessionId = classSessionId;
                $rootScope.mediaItems = [];
                $scope.isLms = false;
                $scope.isTutor = isTutor == 'True' ? true : false;
                $scope.loader = null;
                $scope.currentPaneIndex = $scope.$index;
                $scope.iframeUrl = 'https://schoolofcoding4schools.com/';
                //USE $ROOTSCOPE IN THESE SUB CONTROLLERS TO AVOID SCOPE ISSUES WITH THE VIEWS

                $scope.init = function (paneId, toolBar) {
                    $scope.paneId = paneId;
                    $scope.toolBar = toolBar;
                    $scope.loader = document.getElementById('loader_' + $scope.paneId);
                  //$scope.openLmsPage();
                   
                };

                $scope.openLmsPage = function () {
                    $scope.showLoader();
                    $scope.myLmsContent = {
                        "classSessionId": $scope.classSessionId,
                        "content": "https://soclearning.com/",
                        "name": "LMS",
                        "type": "Iframe"
                    }
                    console.log($scope.mediaItems); debugger;

                    if ($scope.myLmsContent) {
                        SessionMediasService.getForClassroom({ classSessionId: $scope.classSessionId, Name: 'LMS' }, $scope.myLmsContent, function (success) {
                            $scope.result = success;
                            if ($scope.result.length > 0) {
                                $scope.result = success[0];
                                $scope.result.fullScreen = true;
                                $scope.mediaItems.push($scope.result);
                                $scope.hideLoader();
                                $rootScope.$broadcast('addMedia', { sessionMediaId: $scope.result.sessionMediaId });
                            } else {
                                SessionMediasService.save({ classSessionId: $scope.classSessionId }, $scope.myLmsContent, function (success) {
                                    $scope.result = success;
                                    $scope.hideLoader();
                                    $scope.result.fullScreen = true;
                                    $scope.mediaItems.push($scope.result);
                                    $rootScope.$broadcast('addMedia', { sessionMediaId: result.sessionMediaId });
                                    $scope.hideLoader();
                                }, function (err) {
                                    $scope.hideLoader();
                                });
                            }
                        }, function (err) {
                            $scope.hideLoader();
                        });
                    }
                }

                $scope.showLoader = function () {
                    $scope.loader.style.display = 'block';
                };
                $scope.hideLoader = function () {
                    $scope.loader.style.display = 'none';
                };

                $scope.$on('toggleToolbar', function (event, data) {
                    if ($scope.paneId == data.paneId) {
                        $scope.toolBar = data.toolBar;
                    }
                }); 

                $('.ytp-play-button').click(function () {
                    alert('play');

                });
            }
        ]);

})();