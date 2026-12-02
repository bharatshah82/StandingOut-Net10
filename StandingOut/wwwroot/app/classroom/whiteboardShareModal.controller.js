(function () {
    angular.module('standingOut.controllers').controller('WhiteboardShareModalController',
        ['$scope', '$log', '$sce', 'close', 'ModalService', 'classSessionId', 'sessionWhiteBoardId', 'whiteBoardUserId', 'userId', 'SessionWhiteBoardsService', 'showRead','isGroup',
            function ($scope, $log, $sce, close, ModalService, classSessionId, sessionWhiteBoardId, whiteBoardUserId, userId, SessionWhiteBoardsService, showRead, isGroup) {
                $scope.classSessionId = classSessionId;
                $scope.sessionWhiteBoardId = sessionWhiteBoardId;
                $scope.userId = userId;
                $scope.whiteBoardUserId = whiteBoardUserId;
                $scope.users = [];
                $scope.readToggle = false;
                $scope.writeToggle = false;
                $scope.showRead = showRead;
                $scope.isGroup = isGroup;
                $scope.shareAllRead = false;
                $scope.shareAllWrite = false;

                $scope.cancel = function () {
                    close($scope.result, 100);
                };

                $scope.init = function () {
                    $('.loading').show();
                    $scope.getUsers();
                };

                $scope.getUsers = function () {
                    debugger;
                    SessionWhiteBoardsService.getUsersForShare({ classSessionId: $scope.classSessionId, sessionWhiteBoardId: $scope.sessionWhiteBoardId, userId: $scope.userId, individual: !$scope.isGroup, whiteBoardUserId: $scope.whiteBoardUserId }, function (success) {
                        $scope.users = success;
                        $scope.checkWriteToggleValid(true);
                        $scope.checkReadToggleValid(true);
                        $scope.initializeShareAll();

                        $('.loading').hide();
                    }, function (err) {
                        $('.loading').hide();
                    });
                };

                $scope.setWrite = function () {

                    for (var i = 0; i < $scope.users.length; i++) {
                        if ($scope.users[i].write != $scope.writeToggle) {
                            $scope.users[i].write = $scope.writeToggle;
                        }
                    }

                    if ($scope.writeToggle) {
                        $scope.readToggle = true;
                        $scope.setRead();
                    }
                };

                $scope.setRead = function () {
                    for (var i = 0; i < $scope.users.length; i++) {
                        if ($scope.users[i].read != $scope.readToggle && $scope.users[i].userId != $scope.whiteBoardUserId) {
                            $scope.users[i].read = $scope.readToggle;
                        }
                    }

                    if (!$scope.readToggle) {
                        $scope.writeToggle = false;
                        $scope.setWrite();
                    }
                };

                $scope.writeChanged = function (index) {
                    if ($scope.users[index].write && !$scope.users[index].read) {
                        $scope.users[index].read = true;
                        $scope.checkReadToggleValid($scope.users[index].read);
                    }
                    $scope.checkWriteToggleValid($scope.users[index].write);
                    $scope.updateShareAll();
                };
                
                $scope.readChanged = function (index) {
                    if (!$scope.users[index].read && $scope.users[index].write) {
                        $scope.users[index].write = false;
                        $scope.checkWriteToggleValid($scope.users[index].write);
                    }
                    $scope.checkReadToggleValid($scope.users[index].read);
                    $scope.updateShareAll();
                };

                $scope.checkWriteToggleValid = function (newValue) {
                    if (newValue != $scope.writeToggle) {
                        for (var i = 0; i < $scope.users.length; i++) {
                            if ($scope.users[i].write == $scope.writeToggle) {
                                return;
                            }
                        }
                        $scope.writeToggle = newValue;
                    }
                };

                $scope.checkReadToggleValid = function (newValue) {
                    if (newValue != $scope.readToggle) {
                        for (var i = 0; i < $scope.users.length; i++) {
                            if ($scope.users[i].read == $scope.readToggle) {
                                return;
                            }
                        }
                        $scope.readToggle = newValue;
                    }
                };

                $scope.share = function () {
                    close({ users: $scope.users, individual: $scope.showRead, whiteBoardUserId: $scope.whiteBoardUserId }, 100);
                };

               

                $scope.shareAllReadChanged = function () {

                    angular.forEach($scope.users, function (user) {

                        // Skip owner
                        if (user.userId == $scope.whiteBoardUserId)
                            return;

                        // Skip if read is disabled
                        if (!$scope.showRead)
                            return;

                        user.read = $scope.shareAllRead;

                        // If Read is unchecked, remove Write too
                        if (!user.read) {
                            user.write = false;
                        }
                    });
                    $scope.updateShareAll();
                };

                $scope.shareAllWriteChanged = function () {

                    angular.forEach($scope.users, function (user) {

                        if (user.userId == $scope.whiteBoardUserId)
                            return;

                        user.write = $scope.shareAllWrite;

                        // Write requires Read
                        if (user.write) {
                            user.read = true;
                        }
                    });
                    $scope.updateShareAll();
                };
                $scope.updateShareAll = function () {

                    $scope.shareAllRead = $scope.users
                        .filter(x => x.userId != $scope.whiteBoardUserId)
                        .every(x => x.read);

                    $scope.shareAllWrite = $scope.users
                        .filter(x => x.userId != $scope.whiteBoardUserId)
                        .every(x => x.write);
                };
                $scope.initializeShareAll = function () {

                    var users = $scope.users.filter(function (u) {
                        return u.userId != $scope.whiteBoardUserId;
                    });

                    $scope.shareAllRead = users.length > 0 &&
                        users.every(function (u) {
                            return u.read;
                        });

                    $scope.shareAllWrite = users.length > 0 &&
                        users.every(function (u) {
                            return u.write;
                        });
                };

                $scope.init();
            }
        ]);
})();