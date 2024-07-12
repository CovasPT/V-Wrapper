namespace VRepWrapper.Core;

internal class VRepRemoteAPI
{
    private int _clientId = -1;
    public int SimStart(string target, int port) => _clientId = simxStart(target, port, true, true, 500, 5);

    public void SimFinish() => GenericVRepProcedure(() => simxFinish(_clientId));

    public void SimAddStatusbarMessage(string message)
    {
        if (message == null) throw new ArgumentNullException(nameof(message));
        GenericVRepProcedure(() => simxAddStatusbarMessage(_clientId, message, RegularOperationMode.SimxOpmodeOneshot));
    }

    public bool SimxGetConnectionId()
    {
            var value = simxGetConnectionId(_clientId);
        return value != -1;
    }

    private void GenericVRepProcedure(Action action)
    {
        if (_clientId == -1) throw new Exception("Not connected");
        action();
    }

    public int SimGetObjectHandle(string objectName)
    {
        int handle;
        simxGetObjectHandle(_clientId, objectName, out handle, RegularOperationMode.SimxOpmodeOneshotWait);
        return handle;
    }

    public CommandReturnCodes SimSetJointTargetPosition( int jointHandle, float targetPosition)
    {
        //Call function with non-blocking fashion
        CommandReturnCodes x = simxSetJointTargetPosition(_clientId, jointHandle, targetPosition, RegularOperationMode.SimxOpmodeOneshot);
        return x;
    }

    public void SimGetJointPositionInit(int clientId, int jointHandle)
    {
        float pos = 0;
        simxGetJointPosition(clientId, jointHandle, ref pos, RegularOperationMode.SimxOpmodeStreaming);
    }

    public void SimGetJointPositionEnd(int clientId, int jointHandle)
    {
        float pos = 0;
        simxGetJointPosition(clientId, jointHandle, ref pos, RegularOperationMode.SimxOpmodeDiscontinue);
    }

    public float SimGetJointPositionRadian(int clientId, int jointHandle)
    {
        float pos = 0;
        simxGetJointPosition(clientId, jointHandle, ref pos, RegularOperationMode.SimxOpmodeBuffer);
        return pos;
    }

    public float SimGetJointPosition( int jointHandle)
    {
        float pos = 0;
        simxGetJointPosition(_clientId, jointHandle, ref pos, RegularOperationMode.SimxOpmodeBuffer);
        return (float)Math.Round(pos * (180.0 / Math.PI), 2);
    }

    public float SimInicialConnectPosition(int jointHandle)
    {
        float pos = 0;
        simxGetJointPosition(_clientId, jointHandle, ref pos, RegularOperationMode.SimxOpmodeStreaming);
        return pos;
    }

    public void SimSetJointTargetVelocity(int clientId, int jointHandle, float velocity)
    {
        simxSetJointTargetVelocity(clientId, jointHandle, velocity, RegularOperationMode.SimxOpmodeOneshot);
    }

    public float SimGetFloatSignalInit(int clientId, string signalName)
    {
        float val = 0;
        simxGetFloatSignal(clientId, signalName, ref val, RegularOperationMode.SimxOpmodeStreaming);
        return val;
    }

    public CommandReturnCodes SimGetFloatSignalEnd(int clientId, string signalName)
    {
        float val = 0;
        var e = simxGetFloatSignal(clientId, signalName, ref val, RegularOperationMode.SimxOpmodeDiscontinue);
        return e;
    }

    public CommandReturnCodes SimGetFloatSignal(int clientId, string signalName)
    {
        float val = 0;
        var e = simxGetFloatSignal(clientId, signalName, ref val, RegularOperationMode.SimxOpmodeStreaming);
        return e;
    }

    public CommandReturnCodes SimGetIntegerSignalInit(int clientId, string signalName)
    {
        int val = 0;
        var e = simxGetIntegerSignal(clientId, signalName, ref val, RegularOperationMode.SimxOpmodeStreaming);
        return e;
    }

    public CommandReturnCodes SimGetIntegerSignalEnd(int clientId, string signalName, ref int val)
    {
        //int val = 0;
        var e = simxGetIntegerSignal(clientId, signalName, ref val, RegularOperationMode.SimxOpmodeDiscontinue);
        return e;
    }

    public int SimGetIntegerSignal(int clientId, string signalName)
    {
        int val = 0;
        simxGetIntegerSignal(clientId, signalName, ref val, RegularOperationMode.SimxOpmodeStreaming);
        return val;
    }

    [DllImport("Dlls/remoteApi.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern void simxAddStatusbarMessage(int clientId, string message, RegularOperationMode operationMode);

    [DllImport("Dlls/remoteApi.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int simxGetConnectionId(int clientId);

    [DllImport("Dlls/remoteApi.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int simxStart(string connectionAddress, int connectionPort, bool waitUntilConnected, bool doNotReconnectOnceDisconnected, int timeOutInMs, int commThreadCycleInMs);

    [DllImport("Dlls/remoteApi.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern void simxFinish(int clientId);

    [DllImport("Dlls/remoteApi.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern CommandReturnCodes simxGetObjectHandle(int clientId, string objectName, out int handle, RegularOperationMode operationMode);

    [DllImport("Dlls/remoteApi.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern CommandReturnCodes simxSetJointTargetPosition(int clientId, int jointHandle, float targetPosition, RegularOperationMode operationMode);

    [DllImport("Dlls/remoteApi.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern CommandReturnCodes simxGetJointPosition(int clientId, int jointHandle, ref float targetPosition, RegularOperationMode operationMode);

    [DllImport("Dlls/remoteApi.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern CommandReturnCodes simxSetJointTargetVelocity(int clientId, int jointHandle, float velocity, RegularOperationMode operationMode);

    [DllImport("Dlls/remoteApi.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern CommandReturnCodes simxGetFloatSignal(int clientId, string signalName, ref float signalValue, RegularOperationMode operationMode);

    [DllImport("Dlls/remoteApi.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern CommandReturnCodes simxGetIntegerSignal(int clientId, string signalName, ref int signalValue, RegularOperationMode operationMode);

    [DllImport("Dlls/remoteApi.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern CommandReturnCodes simxGetStringSignal(int clientId, string signalName, ref nint signalValue, ref int signalLength, RegularOperationMode operationMode);



    internal string SimAddStatusbarMessage(string consoleMessage, object port)
    {
        throw new NotImplementedException();
    }

    internal enum CommandReturnCodes
    {
        SimxReturnOk = 0,
        SimxReturnNovalueFlag = 1,
        SimxReturnTimeoutFlag = 2,
        SimxReturnIllegalOpmodeFlag = 4,
        SimxReturnRemoteErrorFlag = 8,
        SimxReturnSplitProgressFlag = 16,
        SimxReturnLocalErrorFlag = 32,
        SimxReturnInitializeErrorFlag = 64,
    }

    internal enum RegularOperationMode
    {
        SimxOpmodeOneshot = 0,
        SimxOpmodeBlocking = 65536,
        SimxOpmodeOneshotWait = 65536,
        SimxOpmodeContinuous = 131072,
        SimxOpmodeStreaming = 131072,

        SimxOpmodeOneshotSplit = 196608,
        SimxOpmodeContinuousSplit = 262144,
        SimxOpmodeStreamingSplit = 262144,

        SimxOpmodeDiscontinue = 327680,
        SimxOpmodeBuffer = 393216,
        SimxOpmodeRemove = 458752,
    }

    internal enum SceneObjectTypes
    {
        SimObjectShapeType = 0,
        SimObjectJointType = 1,
        SimObjectGraphType = 2,
        SimObjectCameraType = 3,
        SimObjectDummyType = 4,
        SimObjectProximitysensorType = 5,
        SimObjectReserved1 = 6,
        SimObjectReserved2 = 7,
        SimObjectPathType = 8,
        SimObjectVisionsensorType = 9,
        SimObjectVolumeType = 10,
        SimObjectMillType = 11,
        SimObjectForcesensorType = 12,
        SimObjectLightType = 13,
        SimObjectMirrorType = 14,
    }

    internal enum GeneralObjectTypes
    {
        SimAppobjObjectType = 109,
        SimAppobjCollisionType = 110,
        SimAppobjDistanceType = 111,
        SimAppobjSimulationType = 112,
        SimAppobjIkType = 113,
        SimAppobjConstraintsolverType = 114,
        SimAppobjCollectionType = 115,
        SimAppobjUiType = 116,
        SimAppobjScriptType = 117,
        SimAppobjPathplanningType = 118,
        SimAppobjReservedType = 119,
        SimAppobjTextureType = 120,
    }

    internal enum IkCalculationMethods
    {
        SimIkPseudoInverseMethod = 0,
        SimIkDampedLeastSquaresMethod = 1,
        SimIkJacobianTransposeMethod = 2,
    }

    internal enum IkConstraints
    {
        SimIkXConstraint = 1,
        SimIkYConstraint = 2,
        SimIkZConstraint = 4,
        SimIkAlphaBetaConstraint = 8,
        SimIkGammaConstraint = 16,
        SimIkAvoidanceConstraint = 64,
    }

    internal enum IkCalculationResults
    {
        SimIkresultNotPerformed = 0,
        SimIkresultSuccess = 1,
        SimIkresultFail = 2,
    }

    internal enum SceneObjectSubTypes
    {
        SimLightOmnidirectionalSubtype = 1,
        SimLightSpotSubtype = 2,
        SimLightDirectionalSubtype = 3,
        SimJointRevoluteSubtype = 10,
        SimJointPrismaticSubtype = 11,
        SimJointSphericalSubtype = 12,
        SimShapeSimpleshapeSubtype = 20,
        SimShapeMultishapeSubtype = 21,
        SimProximitysensorPyramidSubtype = 30,
        SimProximitysensorCylinderSubtype = 31,
        SimProximitysensorDiscSubtype = 32,
        SimProximitysensorConeSubtype = 33,
        SimProximitysensorRaySubtype = 34,
        SimMillPyramidSubtype = 40,
        SimMillCylinderSubtype = 41,
        SimMillDiscSubtype = 42,
        SimMillConeSubtype = 42,
        SimObjectNoSubtype = 200,
    }

    internal enum SceneObjectMainProperties
    {
        SimObjectspecialpropertyCollidable = 1,
        SimObjectspecialpropertyMeasurable = 2,
        SimObjectspecialpropertyDetectableUltrasonic = 16,
        SimObjectspecialpropertyDetectableInfrared = 32,
        SimObjectspecialpropertyDetectableLaser = 64,
        SimObjectspecialpropertyDetectableInductive = 128,
        SimObjectspecialpropertyDetectableCapacitive = 256,
        SimObjectspecialpropertyRenderable = 512,
        SimObjectspecialpropertyDetectableAll = 496,
        SimObjectspecialpropertyCuttable = 1024,
        SimObjectspecialpropertyPathplanningIgnored = 2048,
    }

    internal enum ModelProperties
    {
        SimModelpropertyNotCollidable = 1,
        SimModelpropertyNotMeasurable = 2,
        SimModelpropertyNotRenderable = 4,
        SimModelpropertyNotDetectable = 8,
        SimModelpropertyNotCuttable = 16,
        SimModelpropertyNotDynamic = 32,
        SimModelpropertyNotRespondable = 64,
        SimModelpropertyNotReset = 128,
        SimModelpropertyNotVisible = 256,
        SimModelpropertyNotModel = 61440,
    }

    internal enum SimMessages
    {
        SimMessageUiButtonStateChange = 0,
        SimMessageReserved9 = 1,
        SimMessageObjectSelectionChanged = 2,
        SimMessageReserved10 = 3,
        SimMessageModelLoaded = 4,
        SimMessageReserved11 = 5,
        SimMessageKeypress = 6,
        SimMessageBannerclicked = 7,
        SimMessageForCApiOnlyStart = 256,
        SimMessageReserved1 = 257,
        SimMessageReserved2 = 258,
        SimMessageReserved3 = 259,
        SimMessageEventcallbackScenesave = 260,
        SimMessageEventcallbackModelsave = 261,
        SimMessageEventcallbackModuleopen = 262,
        SimMessageEventcallbackModulehandle = 263,
        SimMessageEventcallbackModuleclose = 264,
        SimMessageReserved4 = 265,
        SimMessageReserved5 = 266,
        SimMessageReserved6 = 267,
        SimMessageReserved7 = 268,
        SimMessageEventcallbackInstancepass = 269,
        SimMessageEventcallbackBroadcast = 270,
        SimMessageEventcallbackImagefilterEnumreset = 271,
        SimMessageEventcallbackImagefilterEnumerate = 272,
        SimMessageEventcallbackImagefilterAdjustparams = 273,
        SimMessageEventcallbackImagefilterReserved = 274,
        SimMessageEventcallbackImagefilterProcess = 275,
        SimMessageEventcallbackReserved1 = 276,
        SimMessageEventcallbackReserved2 = 277,
        SimMessageEventcallbackReserved3 = 278,
        SimMessageEventcallbackReserved4 = 279,
        SimMessageEventcallbackAbouttoundo = 280,
        SimMessageEventcallbackUndoperformed = 281,
        SimMessageEventcallbackAbouttoredo = 282,
        SimMessageEventcallbackRedoperformed = 283,
        SimMessageEventcallbackScripticondblclick = 284,
        SimMessageEventcallbackSimulationabouttostart = 285,
        SimMessageEventcallbackSimulationended = 286,
        SimMessageEventcallbackReserved5 = 287,
        SimMessageEventcallbackKeypress = 288,
        SimMessageEventcallbackModulehandleinsensingpart = 289,
        SimMessageEventcallbackRenderingpass = 290,
        SimMessageEventcallbackBannerclicked = 291,
        SimMessageEventcallbackMenuitemselected = 292,
        SimMessageEventcallbackRefreshdialogs = 293,
        SimMessageEventcallbackSceneloaded = 294,
        SimMessageEventcallbackModelloaded = 295,
        SimMessageEventcallbackInstanceswitch = 296,
        SimMessageEventcallbackGuipass = 297,
        SimMessageEventcallbackMainscriptabouttobecalled = 298,
        SimMessageEventcallbackRmlposition = 299,
        SimMessageEventcallbackRmlvelocity = 300,

        SimMessageSimulationStartResumeRequest = 4096,
        SimMessageSimulationPauseRequest = 4097,
        SimMessageSimulationStopRequest = 4098,
    }

    internal enum SceneObjectProperties
    {
        SimObjectpropertyCollapsed = 16,
        SimObjectpropertySelectable = 32,
        SimObjectpropertyReserved7 = 64,
        SimObjectpropertySelectmodelbaseinstead = 128,
        SimObjectpropertyDontshowasinsidemodel = 256,
        SimObjectpropertyCanupdatedna = 1024,
        SimObjectpropertySelectinvisible = 2048,
        SimObjectpropertyDepthinvisible = 4096,
    }


    internal enum MessageHeaderStructure
    {
        SimxHeaderoffsetCrc = 0,
        SimxHeaderoffsetVersion = 2,
        SimxHeaderoffsetMessageId = 3,
        SimxHeaderoffsetClientTime = 7,
        SimxHeaderoffsetServerTime = 11,
        SimxHeaderoffsetSceneId = 15,
        SimxHeaderoffsetServerState = 17,
    }


    internal enum CommandHeader
    {
        SimxCmdheaderoffsetMemSize = 0,
        SimxCmdheaderoffsetFullMemSize = 4,
        SimxCmdheaderoffsetPdataOffset0 = 8,
        SimxCmdheaderoffsetPdataOffset1 = 10,
        SimxCmdheaderoffsetCmd = 14,
        SimxCmdheaderoffsetDelayOrSplit = 18,
        SimxCmdheaderoffsetSimTime = 20,
        SimxCmdheaderoffsetStatus = 24,
        SimxCmdheaderoffsetReserved = 25,
    }


}
