(function () {
    angular.module('standingOut.controllers').controller('PaneWebCamController',
        ['$scope', '$rootScope', '$timeout', '$sce','ModalService',
            function ($scope, $rootScope, $timeout, $sce, ModalService) {
                $scope.classSessionId = classSessionId;
                $scope.init = function (paneId) {
                    $scope.paneId = paneId;
                };
                $scope.init();
            }
        ]);
})();