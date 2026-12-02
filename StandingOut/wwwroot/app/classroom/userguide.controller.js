(function () {
    angular.module('standingOut.controllers').controller('UserGuideController',
        ['$scope', '$rootScope', '$timeout', '$sce', 'ModalService',
            function ($scope, $rootScope, $timeout, $sce, ModalService) {
                $scope.classSessionId = classSessionId;
                $scope.isTutor = isTutor == 'True' ? true : false;

                //USE $ROOTSCOPE IN THESE SUB CONTROLLERS TO AVOID SCOPE ISSUES WITH THE VIEWS

                $scope.init = function (paneId, toolBar, callbackSuccess, callbackFail, studentId = null, sharedFolder = false) {
                    $scope.paneId = paneId;
                    $scope.loader = document.getElementById('loader_' + $scope.paneId);
                    //$scope.showLoader();
                    $scope.toolBar = false;

                };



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


            }
        ]);
})();