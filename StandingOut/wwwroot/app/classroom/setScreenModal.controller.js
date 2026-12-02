(function () {
    angular.module('standingOut.controllers').controller('SetScreenModalController',
        ['$scope', 'close',
            function ($scope, close) {
                $scope.currentUserType = currentUserType;

                $scope.init = function () {
                    
                };

                $scope.expand = function () {
                    close('Expand', 100);
                };
                $scope.full = function () {
                    close('Full', 100);
                };

                $scope.cancel = function () {
                    close(null, 100);
                };

                $scope.init();
            }
        ]);
})();