

(function () {
    angular.module('standingOut.controllers').controller('ClassroomMainController',
        ['$scope', '$rootScope', '$timeout', 'ModalService', 'ClassroomSessionsService', 'SystemToolsService',
            function ($scope, $rootScope, $timeout, ModalService, ClassroomSessionsService, SystemToolsService) {
                $scope.classSessionId = classSessionId;
                $rootScope.currentUserName = currentUserName;
                $rootScope.tutorUserId = tutorUserId;
                
                $scope.fullScreenForced = false;
                $scope.maximumPanes = 4; // NOT used
                $rootScope.isLiveMode = false;
                $rootScope.isInLiveMode = false;
                $rootScope.selectedRoom = null;
                $scope.webCamHtml = null;
                $rootScope.isAllowLiveView = isAllowLiveView;
                $rootScope.isEnableVideo = true;
                $rootScope.isEnableMic = true;
                $rootScope.isEnableScreenShare = true;
                $rootScope.isEnableLiveView = false
                $rootScope.isTutorCommandOpen = false;
                $rootScope.isOpenInPane = false;
                $rootScope.isOpenInSideBar = false;
                $rootScope.isWebCamOpenInPane = false;
                $rootScope.isFullPane = false;
                $rootScope.showFooter = false;
                $rootScope.noOfPaneOpen = 0;
                $rootScope.currentUserType = currentUserType;
                $rootScope.eventList = [];
                $scope.currentPages = [
                    { type: 'none', show: true, ngInclude: '', fullScreen: false, toolBar: true, id: 1, commandHeld: false },
                    { type: 'none', show: false, ngInclude: '', fullScreen: false, toolBar: true, id: 2, commandHeld: false, paneNo: 1 },
                    { type: 'none', show: false, ngInclude: '', fullScreen: false, toolBar: true, id: 3, commandHeld: false, paneNo: 1 },
                    { type: 'none', show: false, ngInclude: '', fullScreen: false, toolBar: true, id: 4, commandHeld: false, paneNo: 1 }
                ];
                $scope.paneClassList = ['full', 'half', 'thirds', 'quad'];
                $scope.selectedPane = 'full';
                $scope.tools = [];
                $scope.fullScreenOn = false;
                $scope.awaitingWhiteboard = null;
                $scope.awaitingFolder = null;
                $scope.uuIdLookUp = []; for (var i = 0; i < 256; i++) { $scope.uuIdLookUp[i] = (i < 16 ? '0' : '') + (i).toString(16); }
                $scope.heldCommands = [];
                $scope.mainPageToggleButton = false;
                $scope.evHistoryModel = [];
                $scope.hubUrl = hubUrl;

                /* Live View Connection Start*/

                $scope.liveViewConnection = new signalR.HubConnectionBuilder()
                    .withUrl($scope.hubUrl + '/hubs/liveview', { accessTokenFactory: () => { return accessToken; } }).build();

                $scope.liveViewConnection.start().then(function () {
                    //console.log("Live view connection started");
                }).catch(function (err) {
                    //failed to connect
                    return console.error(err.toString());
                });
                $scope.liveViewConnection.onclose(function () {
                    //console.log("Live view connection close");
                    $scope.signalRReconnect();
                });

                /* Live View Connection End*/


                //triggered by header controller view options
                $scope.$on('change_pane', function (event, args) {
                    $scope.changeView(args);
                });

                $scope.toggleToolbar = function (index, paneId) {
                    $scope.currentPages[index].toolBar = !$scope.currentPages[index].toolBar;
                    $rootScope.$broadcast('toggleToolbar', { paneId: paneId, toolBar: $scope.currentPages[index].toolBar });
                };

                $scope.changeView = function (paneSelection, idx, add) {
                    if ($(window).width() < 1400) {
                        $('.view--headerVisible').css('height', 'calc(130vh - (5px + (15px * 2) + 6px))')
                    }

                    if ($scope.fullScreenOn && !$scope.fullScreenForced) {
                        for (var i = 0; i < $scope.currentPages.length; i++) {
                            if ($scope.currentPages[i].fullScreen) {
                                $scope.currentPages[i].fullScreen = false;
                                break;
                            }
                        }
                        $scope.fullScreenOn = false;
                    }

                    if (idx == undefined || add) {
                        var shouldBeShown = _.findIndex($scope.paneClassList, function (itm, index) { return itm == paneSelection; }) + 1;
                        var currentShownPanes = 0;
                        for (var j = 0; j < $scope.currentPages.length; j++) {
                            if ($scope.currentPages[j].show) {
                                currentShownPanes++;
                            }
                        }

                        if (currentShownPanes > shouldBeShown) {
                            // Remove pane
                            while (currentShownPanes > shouldBeShown) {
                                var paneToGo = undefined;
                                for (var k = 0; k < $scope.currentPages.length; k++) {
                                    if ($scope.currentPages[k].type == 'none' && $scope.currentPages[k].show) {
                                        paneToGo = k;
                                        break;
                                    }
                                }

                                if (paneToGo == undefined) {
                                    for (var a = $scope.currentPages.length - 1; a >= 0; a--) {
                                        if ($scope.currentPages[a].show && $scope.currentPages[a].type != 'webcam') {
                                            paneToGo = a;
                                            break;
                                        }
                                    }
                                }

                                if (paneToGo == currentShownPanes - 1) {
                                    $scope.currentPages[paneToGo].show = false;
                                }
                                else {
                                    $scope.currentPages.push($scope.currentPages.splice(paneToGo, 1)[0]);
                                    $scope.currentPages[$scope.currentPages.length - 1].show = false;
                                }

                                currentShownPanes--;
                            }

                        }
                        else {
                            // Add pane
                            while (currentShownPanes < shouldBeShown) {
                                var paneToAdd = undefined;
                                if (idx == undefined) {
                                    for (var b = 0; b < $scope.currentPages.length; b++) {
                                        if ($scope.currentPages[b].type != 'none' && !$scope.currentPages[b].show) {
                                            paneToAdd = b;
                                            break;
                                        }
                                    }
                                }
                                else {
                                    paneToAdd = idx;
                                }

                                if (paneToAdd == undefined) {
                                    for (var c = 0; c < $scope.currentPages.length; c++) {
                                        if (!$scope.currentPages[c].show) {
                                            paneToAdd = c;
                                            break;
                                        }
                                    }
                                }

                                if (paneToAdd == currentShownPanes - 1) {
                                    $scope.currentPages[paneToAdd].show = true;
                                }
                                else {
                                    $scope.currentPages.splice(currentShownPanes, 0, $scope.currentPages.splice(paneToAdd, 1)[0]);
                                    $scope.currentPages[currentShownPanes].show = true;
                                }

                                currentShownPanes++;
                            }

                        }
                    }
                    else {
                        $scope.currentPages.push($scope.currentPages.splice(idx, 1)[0]);
                        $scope.currentPages[$scope.currentPages.length - 1].show = false;
                    }

                    $scope.selectedPane = paneSelection;
                    if (idx && $scope.currentPages[idx].type == 'WebCam') {
                        $rootScope.expandCam();
                    }
                };

                $scope.setFullscreen = function (idx) {

                    if ($rootScope.checkSessionStart()) {
                        $scope.currentPages[idx].fullScreen = !$scope.currentPages[idx].fullScreen;
                    }
                    $scope.fullScreenOn = $scope.currentPages[idx].fullScreen;
                    if ($scope.fullScreenOn) {
                        $rootScope.isFullPane = true;
                        $rootScope.setEventHistory('FullScreenOn', 'add', idx);
                    }
                    else {
                        $rootScope.isFullPane = false;
                        $rootScope.setEventHistory('FullScreenOn', 'close', idx);
                    }

                    if (idx && $scope.currentPages[idx].type == 'WebCam') {
                        $rootScope.expandCam();
                    }
                };

                $scope.fullScreenActive = function () {
                    for (var i = 0; i < $scope.currentPages.length; i++) {
                        if ($scope.currentPages[i].fullScreen) {
                            return true;
                        }
                    }
                    return false;
                };

                $scope.uuIdGeneration = function () {
                    var k = ['x', 'x', 'x', 'x', '-', 'x', 'x', '-', '4', 'x', '-', 'y', 'x', '-', 'x', 'x', 'x', 'x', 'x', 'x'];
                    var u = '', i = 0, rb = Math.random() * 0xffffffff | 0;
                    while (i++ < 20) {
                        var c = k[i - 1], r = rb & 0xff, v = c == 'x' ? r : (c == 'y' ? (r & 0x3f | 0x80) : (r & 0xf | 0x40));
                        u += (c == '-') ? c : $scope.uuIdLookUp[v]; rb = i % 4 == 0 ? Math.random() * 0xffffffff | 0 : rb >> 8;
                    }
                    return u;
                };

                $scope.setWebCamInPane = function () {
                    setTimeout(function () {
                        var elementExists = document.getElementById("paneWebCam");
                        if (!elementExists) {
                            $scope.setWebCamInPane();
                        }
                        else {
                            $("#sideBarWebCam").children().appendTo("#paneWebCam");
                            $("#floaterPanel").addClass("unsetWebCamStyle");
                            $rootScope.togglePanelForPane(false);
                            /*$rootScope.webCamPanelSetStyle();*/
                            $rootScope.expandCam();
                            var webcamTool = document.getElementById('webcamTool');
                            webcamTool.style.display = 'inline-flex';
                            var webCamGrid = document.getElementById('webCamGrid');
                            webCamGrid.style.marginTop = null;
                            webCamGrid.style.height = null;
                        }
                    }, 100);
                }



                $scope.currentPages = [
                    { type: 'none', show: true, ngInclude: '', fullScreen: false, toolBar: true, id: $scope.uuIdGeneration() },
                    { type: 'none', show: false, ngInclude: '', fullScreen: false, toolBar: true, id: $scope.uuIdGeneration() },
                    { type: 'none', show: false, ngInclude: '', fullScreen: false, toolBar: true, id: $scope.uuIdGeneration() },
                    { type: 'none', show: false, ngInclude: '', fullScreen: false, toolBar: true, id: $scope.uuIdGeneration() }
                ];



                // This is when a file is attempted to be imported into a whiteboard from google drive
                $scope.$on("WhiteboardAvailableForImportFromFile", function (event, data) {
                    // First we need to see if there is a whiteboard tab THAT IS SHOWING
                    for (var i = 0; i < $scope.currentPages.length; i++) {
                        if ($scope.currentPages[i].show && $scope.currentPages[i].type == 'Whiteboard') {
                            // There is one, wooo, continue to the whiteboard controller for checks
                            $rootScope.$broadcast("WhiteboardAvailableForImportFromHeader", data);
                            return;
                        }
                    }
                    // There isn't - inform the user and send a response
                    toastr.clear();
                    toastr.error('A whiteboard must be open to import from Google drive into');
                    $rootScope.$broadcast("WhiteboardAvailableForImportResponse", { importAvailable: false });
                });

                // Gets pane ='full', 'half', 'thirds', 'quad'
                $scope.changePaneFile = function (pane) {

                    if ($rootScope.checkSessionStart()) {
                        ClassroomSessionsService.updateChangePaneListeners(pane);
                    }
                };

                $rootScope.openBrowser = function () {
                    var paneSet = false;
                    var paneVisible = true;
                    var indexToUse = -1;
                    for (var i = 0; i < $scope.currentPages.length; i++) {
                        if ($scope.currentPages[i].type == 'none') {
                            for (var j = 0; j < $scope.tools.length; j++) {
                                if ($scope.tools[j].name == 'Browser') {
                                    paneSet = true;
                                    indexToUse = i;
                                    paneVisible = $scope.currentPages[i].show;
                                    $scope.currentPages[i] = {
                                        type: 'Browser',
                                        show: $scope.currentPages[i].show,
                                        ngInclude: $scope.tools[j].ngInclude,
                                        fullScreen: $scope.currentPages[i].fullScreen,
                                        id: $scope.uuIdGeneration()
                                    };
                                    break;
                                }
                            }
                            break;
                        }
                    }
                    if (paneSet) {
                        if (!paneVisible) {
                            $scope.changeView($scope.paneClassList[$scope.paneClassList.indexOf($scope.selectedPane) + 1], indexToUse, true);
                            setTimeout(function () {
                                $scope.evHistoryModel.push({ EventTitle: 'Pane', EventValue: $scope.selectedPane })
                                $scope.evHistoryModel.push({ EventTitle: 'Browser', EventValue: 'open', PaneIndex: indexToUse })
                                $rootScope.setMultiEventHistory();
                            }, 1000)
                        }
                        else {
                            setTimeout(function () {
                                $scope.evHistoryModel.push({ EventTitle: 'Pane', EventValue: $scope.selectedPane })
                                $scope.evHistoryModel.push({ EventTitle: 'Browser', EventValue: 'open', PaneIndex: indexToUse })
                                $rootScope.setMultiEventHistory();
                            }, 1000)
                        }
                    }
                    else {
                        toastr.clear();
                        toastr.error('Please close a pane to use this tool');


                    }
                }

                $rootScope.openFile = function () {
                    var paneSet = false;
                    var paneVisible = true;
                    var indexToUse = -1;
                    for (var i = 0; i < $scope.currentPages.length; i++) {
                        if ($scope.currentPages[i].type == 'none') {
                            for (var j = 0; j < $scope.tools.length; j++) {
                                if ($scope.tools[j].name == 'File') {
                                    paneSet = true;
                                    indexToUse = i;
                                    paneVisible = $scope.currentPages[i].show;
                                    $scope.currentPages[i] = {
                                        type: 'File',
                                        show: $scope.currentPages[i].show,
                                        ngInclude: $scope.tools[j].ngInclude,
                                        fullScreen: $scope.currentPages[i].fullScreen,
                                        id: $scope.uuIdGeneration()
                                    };
                                    break;
                                }
                            }
                            break;
                        }
                    }
                    if (paneSet) {
                        if (!paneVisible) {
                            $scope.changeView($scope.paneClassList[$scope.paneClassList.indexOf($scope.selectedPane) + 1], indexToUse, true);
                            setTimeout(function () {
                                $scope.evHistoryModel.push({ EventTitle: 'Pane', EventValue: $scope.selectedPane })
                                $scope.evHistoryModel.push({ EventTitle: 'File', EventValue: 'open', PaneIndex: indexToUse })
                                $rootScope.setMultiEventHistory();
                            }, 1000)
                        }
                        else {
                            setTimeout(function () {
                                $scope.evHistoryModel.push({ EventTitle: 'Pane', EventValue: $scope.selectedPane })
                                $scope.evHistoryModel.push({ EventTitle: 'File', EventValue: 'open', PaneIndex: indexToUse })
                                $rootScope.setMultiEventHistory();
                            }, 1000)
                        }
                    }
                    else {
                        toastr.clear();
                        toastr.error('Please close a pane to use this tool');


                    }
                }

                $scope.selectTool = function (idx, tool, overrideWarning) {
                    if (!$scope.inUse(tool)) {
                        if ($rootScope.checkSessionStart()) {
                            $scope.currentPages[idx] = {
                                type: tool.name,
                                show: $scope.currentPages[idx].show,
                                ngInclude: tool.ngInclude,
                                fullScreen: $scope.currentPages[idx].fullScreen,
                                /* id: idx*/
                                id: $scope.uuIdGeneration()
                            };
                            if (tool.name == 'WebCam') {
                                $rootScope.isOpenInPane = true;
                                $rootScope.isOpenInSideBar = false;
                                $rootScope.isWebCamOpenInPane = true;
                                $scope.setWebCamInPane();
                            }
                            if (overrideWarning == undefined) {
                                $rootScope.setEventHistory(tool.name, 'open', idx)
                            }
                        }
                    }

                };
                $scope.deselectTool = function (idx, tool, overrideWarning) {
                    
                    if (tool != 'none') {
                        if ($rootScope.currentUserType == 'Student' && tool == 'Whiteboard') {
                            $rootScope.setActiveWhiteBoardTabForStudent(0);
                        }
                        if (tool == 'Whiteboard' && $scope.selectedPane != 'full') {
                            $scope.currentPages[idx].type = 'none';
                            $scope.currentPages[idx].ngInclude = '';
                            tool = 'none';
                            $scope.evHistoryModel.push({ EventTitle: 'Whiteboard', EventValue: 'close', PaneIndex: idx });
                        }
                        if (tool == 'File' && $scope.selectedPane != 'full') {
                            $scope.currentPages[idx].type = 'none';
                            $scope.currentPages[idx].ngInclude = '';
                            tool = 'none';
                            localStorage.removeItem('google_' + idx);
                            $scope.evHistoryModel.push({ EventTitle: 'File', EventValue: 'close', PaneIndex: idx });

                        }
                        if (tool == 'Browser' && $scope.selectedPane != 'full') {
                            $scope.currentPages[idx].type = 'none';
                            $scope.currentPages[idx].ngInclude = '';
                            tool = 'none';
                            $scope.evHistoryModel.push({ EventTitle: 'Browser', EventValue: 'close', PaneIndex: idx });
                        }
                        if (tool == 'WebCam' && $scope.selectedPane != 'full') {
                            $scope.currentPages[idx].type = 'none';
                            $scope.currentPages[idx].ngInclude = '';
                            tool = 'none';
                        }
                        if (tool == 'User Guides' && $scope.selectedPane != 'full') {
                            $scope.currentPages[idx].type = 'none';
                            $scope.currentPages[idx].ngInclude = '';
                            tool = 'none';
                        }

                        if (tool == 'none') {

                            if ($scope.selectedPane == 'quad') {
                                $scope.changeView('thirds', idx);
                                $scope.evHistoryModel.push({ EventTitle: 'Pane', EventValue: 'thirds' });

                            }
                            else if ($scope.selectedPane == 'thirds') {
                                $scope.changeView('half', idx);
                                $scope.evHistoryModel.push({ EventTitle: 'Pane', EventValue: 'half' });

                            }
                            else if ($scope.selectedPane == 'half') {
                                $scope.changeView('full', idx);
                                $scope.evHistoryModel.push({ EventTitle: 'Pane', EventValue: 'full' });
                            }
                            



                        }
                        else if (tool == 'webcam') {
                            $rootScope.$broadcast('webcamPaneClosed', {});
                        }
                        else {
                            var requiresWarning = false;
                            for (var i = 0; i < $scope.tools.length; i++) {
                                if ($scope.tools[i].name == tool) {
                                    if ($scope.tools[i].exitWarning) {
                                        requiresWarning = true;
                                    }
                                    break;
                                }
                            }

                            if (overrideWarning || !requiresWarning) {
                                $scope.deselectToolLogic(idx);
                            }
                            else {
                                ModalService.showModal({
                                    templateUrl: '/app/classroom/panelExitModal.html',
                                    controller: 'PanelExitModalController'
                                }).then(function (modal) {
                                    modal.close.then(function (result) {
                                        if (result) {
                                            $scope.deselectToolLogic(idx);
                                        }
                                    });
                                });
                            }
                        }
                    }
                    else {
                        if (tool == 'none') {

                            if ($scope.selectedPane == 'quad') {
                                $scope.changeView('thirds', idx);
                                $scope.evHistoryModel.push({ EventTitle: 'Pane', EventValue: 'thirds' });
                            }
                            else if ($scope.selectedPane == 'thirds') {
                                $scope.changeView('half', idx);
                                $scope.evHistoryModel.push({ EventTitle: 'Pane', EventValue: 'half' });
                            }
                            else if ($scope.selectedPane == 'half') {
                                $scope.changeView('full', idx);
                                $scope.evHistoryModel.push({ EventTitle: 'Pane', EventValue: 'full' });
                            }

                            $scope.evHistoryModel.push({ EventTitle: 'Empty', EventValue: 'close', PaneIndex: idx });

                        }
                    }
                    $rootScope.setMultiEventHistory();
                };
                //$scope.deselectTool = function (idx, tool, overrideWarning) {

                //    /* $('#saveImgz').css('display', 'none');*/
                //    var googleIdPaneSelection = localStorage.getItem('google_' + idx);
                //    if (googleIdPaneSelection) {
                //        if (tool == 'File') {
                //            $scope.currentPages[idx].type = 'none';
                //            $scope.currentPages[idx].ngInclude = '';
                //            tool = 'none';
                //            localStorage.removeItem('google_' + idx);
                //        }
                //    }


                //    //this code of close web cam from pane and open in side bar
                //    if (tool == 'WebCam') {
                //        //$scope.webCamHtml = $('#paneWebCam').html();
                //        //$rootScope.openInSideBar(true);
                //        $scope.currentPages[idx].type = 'none';
                //        $scope.currentPages[idx].ngInclude = '';
                //        tool = 'none';
                //    }
                //    if (tool != 'none') {

                //        if ($rootScope.currentUserType == 'Student' && tool == 'Whiteboard') {
                //            $rootScope.setActiveWhiteBoardTabForStudent(0);
                //        }
                //        $rootScope.setEventHistory(tool, 'close', idx)
                //    }

                //    if (tool == 'none') {

                //        if ($scope.selectedPane == 'quad') {
                //            $scope.changeView('thirds', idx);
                //            $rootScope.setEventHistory('Pane', 'thirds')
                //        }
                //        else if ($scope.selectedPane == 'thirds') {
                //            $scope.changeView('half', idx);
                //            $rootScope.setEventHistory('Pane', 'half')
                //        }
                //        else if ($scope.selectedPane == 'half') {
                //            $scope.changeView('full', idx);
                //            $rootScope.setEventHistory('Pane', 'full')
                //        }
                //    }
                //    else if (tool == 'webcam') {
                //        $rootScope.$broadcast('webcamPaneClosed', {});
                //    }
                //    else {
                //        var requiresWarning = false;
                //        for (var i = 0; i < $scope.tools.length; i++) {
                //            if ($scope.tools[i].name == tool) {
                //                if ($scope.tools[i].exitWarning) {
                //                    requiresWarning = true;
                //                }
                //                break;
                //            }
                //        }

                //        if (overrideWarning || !requiresWarning) {
                //            $scope.deselectToolLogic(idx);
                //        }
                //        else {
                //            ModalService.showModal({
                //                templateUrl: '/app/classroom/panelExitModal.html',
                //                controller: 'PanelExitModalController'
                //            }).then(function (modal) {
                //                modal.close.then(function (result) {
                //                    if (result) {
                //                        $scope.deselectToolLogic(idx);
                //                    }
                //                });
                //            });
                //        }
                //    }
                //};
                $scope.deselectToolLogic = function (idx) {
                    //lokendra
                    //var myCurrentPane = $scope.selectedPane;
                    //if (idx != null) {
                    //    $scope.currentPages[idx].show = idx == 0 ? true: false;
                    //    $scope.currentPages[idx].type = 'none';
                    //    $scope.currentPages[idx].ngInclude = '';
                    //    var loader = document.getElementById('loader_' + $scope.currentPages[idx].id);
                    //    loader.style.display = 'none';
                    //}
                    $rootScope.setEventHistory($scope.currentPages[idx].type, 'close', idx)

                    if (idx != null) {
                        $scope.currentPages[idx].type = 'none';
                        $scope.currentPages[idx].ngInclude = '';
                        var loader = document.getElementById('loader_' + $scope.currentPages[idx].id);
                        loader.style.display = 'none';
                    }


                };

                $scope.inUse = function (tool) {
                    var idx = _.findIndex($scope.currentPages, function (itm, index) { return itm.type == tool.name; });
                    if (idx > -1 && tool.allowMultiple === false) {
                        return true;
                    } else {
                        return false;
                    }
                };

                $scope.init = function () {
                    //$rootScope.openInSideBar(true);
                    if (!$rootScope.hasEventHistory) {
                        $rootScope.setEventHistory('Pane', 'full');
                    }
                    if (performance.navigation.type == 2) {
                        location.reload(true);
                    }

                    SystemToolsService.query({ classSessionId: $scope.classSessionId }, function (success) {
                        setTimeout(function () {
                            $scope.tools = success;
                        }, 500)

                    }, function (err) {
                    });


                };

                $scope.$on('forceFullScreen', function (event, data) {
                    $scope.fullScreenForced = data.forceMode;
                    $scope.currentPages[data.index].fullScreen = data.forceMode;
                });

                $scope.$on('callInPane', function (event, data) {
                    $scope.currentPages[data.paneIndex].type = 'none';
                    $scope.currentPages[data.paneIndex].ngInclude = '';
                    $scope.currentPages[data.paneIndex].type = 'webcam';
                });

                $scope.$on('callOutPane', function (event, data) {
                    $scope.currentPages[data.paneIndex].type = 'none';
                });

                /*************** WEBCAM START ***************/

                $rootScope.alert = function () { alert('webcam') }
                //This code is written for open close webcam in pane and sidebar after new design change dated 21-02-2022
                $scope.$on('openWebCam', function (event, data) {
                    var paneSet = false;
                    var paneVisible = true;
                    var id = null;
                    for (var i = 0; i < $scope.currentPages.length; i++) {
                        if ($scope.currentPages[i].type == 'WebCam') {
                            break;
                        }
                        else if ($scope.currentPages[i].type == 'none' || !$scope.currentPages[i].show) {

                            paneSet = true;
                            if (!$scope.currentPages[i].show) {
                                indexToUse = i;
                                paneVisible = false;
                            }
                            //$rootScope.openInSideBar(false);
                            $scope.currentPages[i].type = 'WebCam';
                            //$scope.currentPages[i].ngInclude = '/app/classroom/webcamv2.html';
                            $scope.currentPages[i].ngInclude = '/app/classroom/paneWebCam.html';
                            break;
                        }

                    }
                    if (paneSet) {
                        if (!paneVisible) {
                            /*  $scope.webCamHtml = $('#sideBarWebCam').html();*/
                            $rootScope.isWebCamOpenInPane = true;
                            $rootScope.openInSideBar(false);
                            $scope.paneClassList.indexOf($scope.selectedPane);
                            $scope.changeView($scope.paneClassList[$scope.paneClassList.indexOf($scope.selectedPane) + 1], indexToUse, true);
                        }
                        else {
                            if ($rootScope.isInLiveMode == true && $rootScope.currentUserType == 'Student') {
                                setTimeout(function () {
                                    $rootScope.openInSideBar(false);
                                }, 1000)
                            }
                            else {
                                $rootScope.openInSideBar(false);
                            }

                        }
                    }

                });
                $rootScope.expandCam = function (isClose) {

                    if ($rootScope.selectedRoom && $rootScope.isOpenInPane && ($scope.selectedPane == 'full' || $scope.fullScreenOn || $scope.mainPageToggleButton)) {
                        let users = $rootScope.selectedRoom.users.filter(x => x.isExpanded == true);
                        /*if (users.length > 1) {*/
                        for (var i = 0; i < users.length; i++) {
                            let camElement = document.getElementById('usr_' + users[i].userId);
                            /* camElement.style.width = 48 + '%';*/
                            /*camElement.style.width = 'auto';*/
                        }
                        //}

                    }
                    else if (isClose) {
                        let users = $rootScope.selectedRoom.users.filter(x => x.isExpanded == true);
                        /*if (users.length > 1) {*/
                        for (var i = 0; i < users.length; i++) {
                            let camElement = document.getElementById('usr_' + users[i].userId);
                            /*camElement.style.width = null;*/
                            /*camElement.style.minHeight = null;*/
                            users[i].isExpanded = false;
                        }
                        //}
                    }
                    else {
                        let users = $rootScope.selectedRoom.users.filter(x => x.isExpanded == true);
                        if (users.length > 0) {
                            for (var i = 0; i < users.length; i++) {
                                let camElement = document.getElementById('usr_' + users[i].userId);
                                /*camElement.style.width = null;*/
                                /*camElement.style.minHeight = '500px';*/

                            }
                        }
                        else {

                        }
                    }

                }
                $rootScope.openInSideBar = function (isVisiable) {
                    if (isVisiable) {
                        $rootScope.isOpenInPane = false;
                        $rootScope.isOpenInSideBar = true;

                        setTimeout(function () {
                            $("#paneWebCam").children().appendTo("#sideBarWebCam");
                            $("#floaterPanel").removeClass("unsetWebCamStyle");
                            $rootScope.expandCam(true);

                        }, 100);
                    }
                    else {
                        $rootScope.isOpenInPane = true;
                        $rootScope.isOpenInSideBar = false;

                        setTimeout(function () {
                            var elementExists = document.getElementById("paneWebCam");
                            if (!elementExists) {
                                $rootScope.openInSideBar(isVisiable);
                            }
                            else {
                                $("#sideBarWebCam").children().appendTo("#paneWebCam");
                                $("#floaterPanel").addClass("unsetWebCamStyle");
                                $rootScope.webCamPanelSetStyle();
                                $rootScope.expandCam();

                            }
                        }, 100);


                    }


                    //if (isVisiable) {
                    //    $rootScope.webCamTemplateUrl = "/app/classroom/webcamv2.html";
                    //    $rootScope.isOpenInPane = false;
                    //    $rootScope.isOpenInSideBar = true;
                    //}
                    //else {
                    //    $rootScope.webCamTemplateUrl = "";
                    //    $rootScope.isOpenInPane = true;
                    //    $rootScope.isOpenInSideBar = false;

                    //}
                }
                $rootScope.closePane = function (indx, type) {
                    $rootScope.isWebCamOpenInPane = false;
                    $rootScope.openInSideBar(true);
                    setTimeout(function () {
                        //let webCamPaneId = $scope.currentPages.findIndex(elem => elem.type == 'WebCam');
                        //if (webCamPaneId != -1) {
                        $rootScope.webCamPanelSetStyle();
                        $scope.deselectTool(indx, type);
                        /* $scope.deselectTool(webCamPaneId, 'WebCam');*/

                        //}
                    }, 100);

                }
                $rootScope.resetWebCam = function (openInSideBar) {
                    if (openInSideBar) {

                        let webCamPaneId = $scope.currentPages.findIndex(elem => elem.type == 'WebCam');
                        if (webCamPaneId != -1) {
                            $rootScope.closePane(webCamPaneId, 'WebCam')
                        }
                    }
                    else {
                        $rootScope.isOpenInPane = false;
                        $rootScope.isOpenInSideBar = false;
                        $("#paneWebCam").children().appendTo("#sideBarWebCam");
                        $("#floaterPanel").removeClass("unsetWebCamStyle");
                        $rootScope.togglePanelForPane(true)
                        let webCamPaneId = $scope.currentPages.findIndex(elem => elem.type == 'WebCam');
                        if (webCamPaneId != -1) {
                            $scope.deselectTool(webCamPaneId, 'WebCam');
                            $rootScope.isWebCamOpenInPane = false;
                        }
                    }


                }
                /*************** WEBCAM END ***************/

                /*************** WHITEBOARD START ***************/

                $scope.$on('openTutorCommandWhiteboard', function (event, data) {
                    var paneSet = false;
                    var paneVisible = true;
                    var indexToUse = -1;
                    for (var k = 0; k < $scope.currentPages.length; k++) {
                        if ($scope.currentPages[k].type == 'Whiteboard') {
                            paneSet = true;
                            if (!$scope.currentPages[k].show) {
                                paneVisible = false;
                                indexToUse = k;
                            }
                            break;
                        }
                    }

                    if (paneSet) {
                        if (!paneVisible) {
                            $scope.changeView($scope.paneClassList[$scope.paneClassList.indexOf($scope.selectedPane) + 1], indexToUse, true);
                        }
                        $rootScope.$broadcast('openMainWhiteboard', data);
                    }
                    else {
                        for (var i = 0; i < $scope.currentPages.length; i++) {
                            if ($scope.currentPages[i].type == 'none' || !$scope.currentPages[i].show) {
                                for (var j = 0; j < $scope.tools.length; j++) {
                                    if ($scope.tools[j].name == 'Whiteboard') {
                                        paneSet = true;
                                        if (!$scope.currentPages[i].show) {
                                            indexToUse = i;
                                            paneVisible = false;
                                        }
                                        $scope.currentPages[i].type = 'Whiteboard';
                                        $scope.currentPages[i].ngInclude = $scope.tools[j].ngInclude;
                                        break;
                                    }
                                }
                                break;
                            }
                        }

                        if (paneSet) {
                            if (!paneVisible) {
                                $scope.paneClassList.indexOf($scope.selectedPane);
                                $scope.changeView($scope.paneClassList[$scope.paneClassList.indexOf($scope.selectedPane) + 1], indexToUse, true);
                            }
                            $scope.awaitingWhiteboard = data;
                        }
                        else {
                            toastr.clear();
                            toastr.error('Please close a pane to use this tool');
                        }
                    }
                });

                $scope.$on('whiteboardPaneLoaded', function () {
                    if ($scope.awaitingWhiteboard != null) {
                        $rootScope.$broadcast('openMainWhiteboard', $scope.awaitingWhiteboard);
                        $scope.awaitingWhiteboard = null;
                    }

                    if ($rootScope.isLiveMode) {
                        $scope.userId = $rootScope.liveViewUserId;
                        $('#qtntab-title-' + $rootScope.activeWhiteBoardTab).click();
                    }
                    else {
                        $('#qtntab-title-' + $rootScope.activeWhiteBoardTab).click();
                    }

                });

                /*************** WHITEBOARD END ***************/

                /*************** AWAITED COMMAND START ***************/

                $scope.$on('awaitedCommand', function (event, data) {
                    for (var i = $scope.heldCommands.length - 1; i >= 0; i--) {
                        if ($scope.heldCommands[i].paneId == data.paneId) {
                            $rootScope.$broadcast($scope.heldCommands[i].commandName, $scope.heldCommands[i].data);
                            $scope.heldCommands.splice(i, 1);
                        }
                    }
                });

                $scope.toggleMainPage = function () {
                    if ($rootScope.isOpenInSideBar) {
                        $("#toggleFlotterPanel").trigger('click');
                    }
                    if ($scope.mainPageToggleButton) {
                        $scope.mainPageToggleButton = false;
                        $rootScope.setEventHistory('MainPageToggleButton', 'Yes', null);
                        //$('.header__info').slideDown(500);
                        //$('.header__viewingOptions').slideDown(500);
                        //$('.header__controls').slideDown(500);
                        $('.Footer').slideDown(1000);
                        $('.header').show(1000);
                        //$('.view__panel--full').css('width', '100%');
                        $('.Webcam__Control-Buttons').slideDown(1000);
                        //$('.mainPageButton').css('padding-right', '20px');
                        $('.view').css('position', 'relative');

                    } else {

                        $scope.mainPageToggleButton = true;
                        $rootScope.setEventHistory('MainPageToggleButton', 'No', null);
                        //$('.mainPageButton').css('padding-right', '20px');
                        //$('.header__info').slideUp(1000);
                        //$('.header__viewingOptions').slideUp(1000);
                        //$('.header__controls').slideUp(1000);
                        $('.header').hide(1000);
                        $('.Footer').slideUp(1000);
                        $('.Webcam__Control-Buttons').slideUp(1000);
                        //$('.view__panel--full').css('width','98.5%');
                        $('.view').css('position', 'unset');
                    }

                }

                /***************  AWAITED COMMAND END ***************/

                /*************** FILE START ***************/

                $scope.$on('openTutorCommandFolder', function (event, data) {
                    var paneSet = false;
                    var paneVisible = true;
                    var indexToUse = -1;
                    for (var i = 0; i < $scope.currentPages.length; i++) {
                        if ($scope.currentPages[i].type == 'none') {
                            for (var j = 0; j < $scope.tools.length; j++) {
                                if ($scope.tools[j].name == 'File') {
                                    paneSet = true;
                                    indexToUse = i;
                                    localStorage.setItem("idx", i);
                                    localStorage.setItem("google_" + i, i);
                                    paneVisible = $scope.currentPages[i].show;
                                    $scope.currentPages[i] = {
                                        type: 'File',
                                        show: $scope.currentPages[i].show,
                                        ngInclude: $scope.tools[j].ngInclude,
                                        fullScreen: $scope.currentPages[i].fullScreen,
                                        id: $scope.uuIdGeneration()
                                    };
                                    if (data.userId != null || data.command == 'openSharedFolder') {
                                        // Hold command here for when file system has started up
                                        $scope.heldCommands.push({ commandName: data.command, paneId: $scope.currentPages[i].id, data: { userId: data.userId, paneId: $scope.currentPages[i].id } });
                                    }
                                    break;
                                }
                            }
                            break;
                        }
                    }
                    if (paneSet) {
                        if (!paneVisible) {
                            $scope.changeView($scope.paneClassList[$scope.paneClassList.indexOf($scope.selectedPane) + 1], indexToUse, true);
                            setTimeout(function () {
                                $scope.evHistoryModel.push({ EventTitle: 'Pane', EventValue: $scope.selectedPane })
                                $scope.evHistoryModel.push({ EventTitle: 'File', EventValue: 'open', PaneIndex: indexToUse })
                                $rootScope.setMultiEventHistory();
                            }, 1000)
                        }
                        else {
                            setTimeout(function () {
                                $scope.evHistoryModel.push({ EventTitle: 'Pane', EventValue: $scope.selectedPane })
                                $scope.evHistoryModel.push({ EventTitle: 'File', EventValue: 'open', PaneIndex: indexToUse })
                                $rootScope.setMultiEventHistory();
                            }, 1000)
                        }
                        $rootScope.$broadcast(data.command, { userId: data.userId, paneId: $scope.currentPages[indexToUse].id });
                    }
                    else {
                        toastr.clear();
                        toastr.error('Please close a pane to use this tool');


                    }
                });
                //$scope.$on('openTutorCommandFolder', function (event, data) {
                //    var paneSet = false;
                //    var paneVisible = true;
                //    var indexToUse = -1;

                //    for (var i = 0; i < $scope.currentPages.length; i++) {

                //        //if ($scope.currentPages[i].type == 'File' && $scope.currentPages[i].show == true) {
                //        //    return;
                //        //}

                //        if ($scope.currentPages[i].type == 'none' || !$scope.currentPages[i].show) {
                //            for (var j = 0; j < $scope.tools.length; j++) {
                //                if ($scope.tools[j].name == 'File') {

                //                    paneSet = true;
                //                    indexToUse = i;
                //                    localStorage.setItem("idx", i);
                //                    localStorage.setItem("google_" + i, i)
                //                    if (!$scope.currentPages[i].show) {
                //                        paneVisible = false;
                //                    }
                //                    $scope.currentPages[i] = {
                //                        type: 'File',
                //                        show: $scope.currentPages[i].show,
                //                        ngInclude: $scope.tools[j].ngInclude,
                //                        fullScreen: $scope.currentPages[i].fullScreen,
                //                        id: $scope.uuIdGeneration()
                //                    };
                //                    if (data.userId != null || data.command == 'openSharedFolder') {
                //                        // Hold command here for when file system has started up
                //                        $scope.heldCommands.push({ commandName: data.command, paneId: $scope.currentPages[i].id, data: { userId: data.userId, paneId: $scope.currentPages[i].id } });
                //                    }
                //                    break;
                //                }
                //            }
                //            break;
                //        }
                //    }

                //    if (paneSet != true) {
                //        for (var k = 0; k < $scope.currentPages.length; k++) {
                //            if ($scope.currentPages[k].type == 'File') {
                //                paneSet = true;
                //                indexToUse = k;
                //                if (!$scope.currentPages[k].show) {
                //                    paneVisible = false;
                //                }
                //                break;
                //            }
                //        }
                //    }

                //    if (paneSet) {
                //        if (!paneVisible) {
                //            $scope.changeView($scope.paneClassList[$scope.paneClassList.indexOf($scope.selectedPane) + 1], indexToUse, true);
                //        }
                //        $rootScope.$broadcast(data.command, { userId: data.userId, paneId: $scope.currentPages[indexToUse].id });
                //    }
                //    else {
                //        for (var i = 0; i < $scope.currentPages.length; i++) {
                //            if ($scope.currentPages[i].type == 'none' || !$scope.currentPages[i].show) {
                //                for (var j = 0; j < $scope.tools.length; j++) {
                //                    if ($scope.tools[j].name == 'File') {
                //                        paneSet = true;
                //                        indexToUse = i;
                //                        if (!$scope.currentPages[i].show) {
                //                            paneVisible = false;
                //                        }
                //                        $scope.currentPages[i] = {
                //                            type: 'File',
                //                            show: $scope.currentPages[i].show,
                //                            ngInclude: $scope.tools[j].ngInclude,
                //                            fullScreen: $scope.currentPages[i].fullScreen,
                //                            id: $scope.uuIdGeneration()
                //                        };
                //                        if (data.userId != null || data.command == 'openSharedFolder') {
                //                            // Hold command here for when file system has started up
                //                            $scope.heldCommands.push({ commandName: data.command, paneId: $scope.currentPages[i].id, data: { userId: data.userId, paneId: $scope.currentPages[i].id } });
                //                        }
                //                        break;
                //                    }
                //                }
                //                break;
                //            }
                //        }

                //        if (paneSet) {
                //            if (!paneVisible) {
                //                $scope.paneClassList.indexOf($scope.selectedPane);
                //                $scope.changeView($scope.paneClassList[$scope.paneClassList.indexOf($scope.selectedPane) + 1], indexToUse, true);
                //            }
                //        }
                //        else {
                //            toastr.clear();
                //            toastr.error('Please close a pane to use this tool');
                //        }
                //    }
                //});

                /*************** FILE END ***************/

                /*************** Screen share Control start ***************/
                $rootScope.setFullScreen = function (room, senderId, screenType) {
                    $scope.liveViewConnection.invoke('setFullScreen', room, senderId, screenType);
                }
                $scope.liveViewConnection.on('getFullScreen', function (room, senderId, screenType) {
                    $rootScope.getFullScreen(room, senderId, screenType);
                });
                /*************** Screen share Control end ***************/

                /*************** Live View Get/Set event start ***************/

                $rootScope.openLiveViewModal = function (action, uid) {
                    $rootScope.checkScreenShareMode(tutorId);
                    $scope.liveViewConnection.invoke('liveViewAction', $scope.classSessionId, action, uid);

                }


                $rootScope.One2OneLiveMode = function (action, uid) {
                    if (action == 'START') {
                        $rootScope.isEnableLiveView = true
                    }
                    else {
                        $rootScope.isEnableLiveView = false
                    }
                    if (!$rootScope.isLiveMode && $rootScope.currentUserType == 'Student' && uid == userId) {
                        if (action == 'START') {
                            $rootScope.isInLiveMode = true
                            /*$rootScope.one2OneCall(tutorId, true);*/
                            $rootScope.$broadcast('openSingleChat', tutorId, true);
                            $rootScope.liveViewDesableTool = 'liveViewToolDesable';
                            /* $rootScope.checkScreenShareMode(uid);*/
                            $rootScope.isAllowLiveView = true;
                            if ($rootScope.isOpenInPane || $rootScope.isOpenInSideBar) {
                                $rootScope.resetWebCam(false);
                            }
                        }
                    }
                }

                $scope.liveViewConnection.on('setLiveViewAction', function (action, uid) {
                    if (action == 'START') {
                        $rootScope.isEnableLiveView = true
                    }
                    else {
                        $rootScope.isEnableLiveView = false
                    }
                    if (!$rootScope.isLiveMode && $rootScope.currentUserType == 'Student' && uid == userId) {

                        if (action == 'START') {
                            //console.log("Live View Start");
                            $rootScope.isInLiveMode = true
                            $rootScope.one2OneCall(tutorId, true);
                            $rootScope.$broadcast('openSingleChat', tutorId, false);
                            $rootScope.liveViewDesableTool = 'liveViewToolDesable';
                            $rootScope.checkScreenShareMode(uid);
                            $rootScope.isAllowLiveView = true;
                            if ($rootScope.isOpenInPane || $rootScope.isOpenInSideBar) {
                                $rootScope.resetWebCam(false);
                            }
                        }
                        else {
                            //console.log("Live View Stop");
                            $rootScope.isInLiveMode = false
                            $rootScope.one2OneCall(tutorId, false);
                            $rootScope.$broadcast('openAllChat');
                            $rootScope.liveViewDesableTool = '';
                            $rootScope.checkScreenShareMode(uid);
                            $rootScope.isAllowLiveView = false;
                        }

                        ModalService.showModal({
                            templateUrl: '/app/classroom/liveViewModal.html',
                            controller: 'LiveViewModalController',
                            inputs: { action: action }
                        }).then(function (modal) {
                            modal.close.then(function (result) {
                                if (result) {

                                }
                            });
                        });
                    }

                });

                //This code not used currently in Live View
                $rootScope.One2OneChatActive = function (IsLiveMode, sId) {
                    //if (IsLiveMode) {
                    //    $scope.liveViewConnection.invoke('getOne2OneChat', true, tutorId, sId);
                    //}
                    //else {
                    //    $scope.liveViewConnection.invoke('getOne2OneChat', false, null,null);
                    //}
                }
                $scope.liveViewConnection.on('setOne2OneChat', function (isOne2One, tId, sId) {
                    //$rootScope.hideChatInLiveView = true;
                    //if (isOne2One && sId == userId) {
                    //    $rootScope.$broadcast('openSingleChat', tId);
                    //   $rootScope.liveViewDesableTool = 'liveViewToolDesable';
                    //}
                    //else if (!isOne2One) {
                    //   $rootScope.$broadcast('openAllChat');
                    //   $rootScope.liveViewDesableTool = '';

                    //}
                });

                $rootScope.setMultiEventHistory = function () {
                    // for (var i = 0; i < $scope.evHistoryModel.length; i++) {
                    //     console.log($scope.evHistoryModel[i])
                    // }
                    let sender = currentUserType;
                    if ($scope.evHistoryModel.length > 0) {
                        let uid = $rootScope.liveViewUserId != undefined ? $rootScope.liveViewUserId : userId;
                        $scope.model = { ClassSessionId: $scope.classSessionId, UserId: uid, TutorId: tutorId, EventJsonData: JSON.stringify($scope.evHistoryModel) }
                        ClassroomSessionsService.setEventHistory({ id: $scope.classSessionId }, model = $scope.model, function (success) {
                            console.log(success);
                            if (success != undefined && success != null) {
                                if ($rootScope.isLiveMode) {
                                    $scope.evHistoryModel = [];
                                    $scope.liveViewConnection.invoke('getLiveView', $scope.classSessionId, uid, sender);
                                }
                            }
                        }, function (err) { })
                    }
                };

                $rootScope.setEventHistory = function (eventTitle, eventValue, paneIndex) {
                    /*console.log({ EventTitle: eventTitle, EventValue: eventValue, PaneIndex: paneIndex })*/
                    let sender = currentUserType;
                    if (!$rootScope.isInLiveMode) {
                        let uid = $rootScope.liveViewUserId != undefined ? $rootScope.liveViewUserId : userId;
                        $scope.model = { ClassSessionId: $scope.classSessionId, UserId: uid, TutorId: tutorId, EventJsonData: JSON.stringify([{ EventTitle: eventTitle, EventValue: eventValue, PaneIndex: paneIndex, }]) }
                        /*console.log('model by'+sender, $scope.model);*/
                        ClassroomSessionsService.setEventHistory({ id: $scope.classSessionId }, model = $scope.model, function (success) {
                            if (success != undefined && success != null) {
                                if ($rootScope.isLiveMode) {
                                    $scope.liveViewConnection.invoke('getLiveView', $scope.classSessionId, uid, sender);
                                }
                            }
                        }, function (err) { })
                    }
                };
                $scope.liveViewConnection.on('setLiveView', function (uid, sender) {

                    if (!$rootScope.isLiveMode && $rootScope.currentUserType == 'Student' && uid == userId && $rootScope.sessionStarted) {
                        $rootScope.getEventHistory(uid)
                    }
                });
                $rootScope.studentRequest = function (action, data) {
                    $scope.liveViewConnection.invoke('sendStudentRequest', action, data);
                }
                $scope.liveViewConnection.on('receivedStudentRequest', function (action, data) {
                    if ($rootScope.isLiveMode && $rootScope.currentUserType == 'Tutor') {
                        if (action == 'OpenInWhiteboard') {
                            $rootScope.$broadcast("WhiteboardAvailableForImportFromFile", data);
                        }
                        if (action == 'RefereshFile') {
                            $rootScope.$broadcast("refereshFile");
                        }
                    }
                });


                $rootScope.getEventHistory = function (userId) {

                    $scope.currentPages = [
                        { type: 'none', show: true, ngInclude: '', fullScreen: false, toolBar: true, id: $scope.uuIdGeneration() },
                        { type: 'none', show: false, ngInclude: '', fullScreen: false, toolBar: true, id: $scope.uuIdGeneration() },
                        { type: 'none', show: false, ngInclude: '', fullScreen: false, toolBar: true, id: $scope.uuIdGeneration() },
                        { type: 'none', show: false, ngInclude: '', fullScreen: false, toolBar: true, id: $scope.uuIdGeneration() }
                    ];


                    $scope.model = { ClassSessionId: $scope.classSessionId, UserId: userId, TutorId: tutorId, }
                    ClassroomSessionsService.getEventHistory({ id: $scope.classSessionId }, model = $scope.model, function (success) {
                        if (success != undefined && success != null) {
                            if ($rootScope.isLiveMode == true) {
                                $rootScope.liveViewUserId = userId;
                                userId = userId
                            }
                            else {
                                $rootScope.liveViewUserId = undefined;
                                userId = userId
                            }
                            if (success.eventList != undefined && success.eventList.length > 0) {
                                let eventList = success.eventList;
                                if (eventList.length > 0) {
                                    $rootScope.eventList = eventList;
                                    const paneEv = eventList.find(elem => elem.eventTitle == "Pane");
                                    if (paneEv.eventValue != null && paneEv.eventValue != undefined) {
                                        $scope.changePaneFile(paneEv.eventValue);
                                    }

                                    const fullScreenOn = eventList.find(elem => elem.eventTitle == "FullScreenOn");
                                    if (fullScreenOn != undefined) {
                                        $scope.setFullscreen(fullScreenOn.paneIndex);
                                    }

                                    for (var i = 0; i < eventList.length; i++) {
                                        for (var j = 0; j < $scope.tools.length; j++) {
                                            if ($scope.tools[j].name == eventList[i].eventTitle) {
                                                $scope.selectTool(eventList[i].paneIndex, $scope.tools[j], true);
                                            }
                                        }

                                        if (eventList[i].eventTitle == "WhiteBoardTabOpen") {
                                            $rootScope.whiteBoardTabOpen = true;
                                        }
                                        else {
                                            $rootScope.whiteBoardTabOpen = false;
                                        }
                                        if (eventList[i].eventTitle == "WhiteBoardTab") {
                                            $rootScope.activeWhiteBoardTab = eventList[i].eventValue;
                                            /* $('#qtntab-title-' + $rootScope.activeWhiteBoardTab).click();*/
                                        }
                                        if (eventList[i].eventTitle == "Paper") {

                                            $('#' + eventList[i].eventValue).click();
                                        }
                                        //else {
                                        //    $rootScope.activeWhiteBoardTab = 0;
                                        //}

                                        if (eventList[i].eventTitle == "FolderId") {
                                            $rootScope.currentFolderId = eventList[i].eventValue;
                                        }
                                        else {
                                            $rootScope.currentFolderId = undefined;
                                        }
                                    }


                                    const mainPageToggle = eventList.find(elem => elem.eventTitle == "MainPageToggleButton");
                                    if (mainPageToggle != undefined) {
                                        $scope.mainPageToggleButton = mainPageToggle.eventValue == 'Yes' ? true : false;
                                        $scope.toggleMainPage();
                                    }
                                }
                            }
                        }

                    }, function (err) {
                    })
                };


                /*************** Live View Get/Set event End ***************/


                $scope.init();
            }

        ]);
})();