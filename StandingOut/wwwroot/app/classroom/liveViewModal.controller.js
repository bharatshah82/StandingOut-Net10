(function () {
    angular.module('standingOut.controllers').controller('LiveViewModalController',
        ['$scope', 'close','action',
            function ($scope, close,action) {
                $scope.currentUserType = currentUserType;
                $scope.action = action;
                $scope.cancel = function () {
                    close(false, 100);
                };

                $scope.init = function () {
                    
                };

                $scope.continue = function (index) {
                    close(true, 100);
                };

                $scope.back = function (index) {
                    close(false, 100);
                };

                $scope.init();
            }
        ]);
})();