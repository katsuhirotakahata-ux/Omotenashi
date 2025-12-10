$.ajaxSetup({
    cache: false, // こいつを追加
});

Main = {
    GET_PARAM_ACTIONS: {
        IC9L20101: "",
        IC9L20130: "",
        IC9L20134: "",
        IC9L20136: "",
        IC9L20137: "",
        IC9L20141: "",
        IC9L09701: "",
        IC9L09702: ""
    },
    CREATE_XML_ACTIONS: {
        IC9L20101: "",
        IC9L20130: "",
        IC9L20134: "",
        IC9L20136: "",
        IC9L20137: "",
        IC9L20141: "",
        IC9L09701: "",
        IC9L09702: ""
    },
    SEND_ACTIONS: {
        IC9L20101: "",
        IC9L20130: "",
        IC9L20134: "",
        IC9L20136: "",
        IC9L20137: "",
        IC9L20141: "",
        IC9L09701: "",
        IC9L09702: ""
    }
}

var selectTub = "";

$(function () {
    // 初期表示処理
    init();

    // 初期表示
    function init() {
        Common.windowResize();

        // パラメータ情報取得
        Common.executePost(
            Main.GET_PARAM_ACTIONS.IC9L20101,
            GetTubSelectParam()
        ).done(function (data) {
            $("#IC9L20101").html(data);
            $("#IC9L20101").show();
            selectTub = "1";
        });
    }

    /////////////////////////////////////////////////////////////////////////
    // 共通設定
    /////////////////////////////////////////////////////////////////////////
    $('input[name="siteSelect"]:radio').change(function () {
        $(".commom-active").removeClass("commom-active");
        $('[data-idx="' + $(this).data("idx") + '"]').addClass("commom-active");
        switch (selectTub) {
            case "1":
                UpdateIC9L20101();
                break;
            case "2":
                UpdateIC9L20134();
                break;
            case "3":
                UpdateIC9L20141();
                break;
            case "4":
                UpdateIC9L20130();
                break;
            case "5":
                UpdateIC9L20136();
                break;
            case "6":
                UpdateIC9L20137();
                break;
            case "7":
                UpdateIC9L09701();
                break;
            case "8":
                UpdateIC9L09702();
                break;
            default:
        }
    });

    /////////////////////////////////////////////////////////////////////////
    // タブエリア
    /////////////////////////////////////////////////////////////////////////
    // タブ選択(IC9L20101)
    $("#TabIC9L20101").on("click", function (aEvent) {
        // タブ初期化
        initTab($(this));

        UpdateIC9L20101();
    });

    // タブ選択(IC9L20134)
    $("#TabIC9L20134").on("click", function (aEvent) {
        // タブ初期化
        initTab($(this));

        // パラメータ情報取得
        UpdateIC9L20134();
    });

    // タブ選択(IC9L20141)
    $("#TabIC9L20141").on("click", function (aEvent) {
        // タブ初期化
        initTab($(this));

        // パラメータ情報取得
        UpdateIC9L20141();
    });

    // タブ選択(IC9L20130)
    $("#TabIC9L20130").on("click", function (aEvent) {
        // タブ初期化
        initTab($(this));

        // パラメータ情報取得
        UpdateIC9L20130();
    });

    // タブ選択(IC9L20136)
    $("#TabIC9L20136").on("click", function (aEvent) {
        // タブ初期化
        initTab($(this));

        // パラメータ情報取得
        UpdateIC9L20136();
    });

    // タブ選択(IC9L20137)
    $("#TabIC9L20137").on("click", function (aEvent) {
        // タブ初期化
        initTab($(this));

        // パラメータ情報取得
        UpdateIC9L20137();
    });

    // タブ選択(IC9L09701)
    $("#TabIC9L09701").on("click", function (aEvent) {
        // タブ初期化
        initTab($(this));

        // パラメータ情報取得
        UpdateIC9L09701();
    });

    // タブ選択(IC9L09702)
    $("#TabIC9L09702").on("click", function (aEvent) {
        // タブ初期化
        initTab($(this));

        // パラメータ情報取得
        UpdateIC9L09702();
    });

    /////////////////////////////////////////////////////////////////////////
    // 送信
    /////////////////////////////////////////////////////////////////////////
    $("#btnPushService").on("click", function (aEvent) {
        var xml = $("#requestXml").text();
        if (xml == "") {
            alert("RequestXMLを生成してください");
            return;
        }

        var postParam = {
            xml: encodeURI(xml),
            serverHost: $(".commom-active").find(".Commom-ServerHost").val(),
            dbUserId: $(".commom-active").find(".Commom-DbUserId").val(),
            dbPassWord: $(".commom-active").find(".Commom-DbPassWrod").val()
        };
        switch (selectTub) {
            case "1":
                SendIC9L20101(postParam);
                break;
            case "2":
                SendIC9L20134(postParam);
                break;
            case "3":
                SendIC9L20141(postParam);
                break;
            case "4":
                SendIC9L20130(postParam);
                break;
            case "5":
                SendIC9L20136(postParam);
                break;
            case "6":
                SendIC9L20137(postParam);
                break;
            case "7":
                SendIC9L09701(postParam);
                break;
            case "8":
                SendIC9L09702(postParam);
                break;
            default:
                break;
        }
    });

    $("#btnCreateXml").on("click", function (aEvent) {

        switch (selectTub) {
            case "1":
                CreateXmlIC9L20101();
                break;
            case "2":
                CreateXmlIC9L20134();
                break;
            case "3":
                CreateXmlIC9L20141();
                break;
            case "4":
                CreateXmlIC9L20130();
                break;
            case "5":
                CreateXmlIC9L20136();
                break;
            case "6":
                CreateXmlIC9L20137();
                break;
            case "7":
                CreateXmlIC9L09701();
                break;
            case "8":
                CreateXmlIC9L09702();
                break;
            default:
                break;
        }

    });

    /////////////////////////////////////////////////////////////////////////
    // パラメータ関連
    /////////////////////////////////////////////////////////////////////////
});

function GetTubSelectParam() {
    var postParam = {
        kaisyaCode: $(".commom-active").find(".Commom-CdKaisya").val(),
        tenpoCode: $(".commom-active").find(".Commom-CdTenpo").val(),
        serverHost: $(".commom-active").find(".Commom-ServerHost").val(),
        dbUserId: $(".commom-active").find(".Commom-DbUserId").val(),
        dbPassWord: $(".commom-active").find(".Commom-DbPassWrod").val(),
        instanceName: $(".commom-active").find(".Commom-DbInstance").val()
    };
    return postParam;
}

function initTab(target) {
    // 非表示
    $(".paramListArea").hide();
    $(".tab").removeClass("active");
    target.addClass("active");
    $("#requestXml").text("");
    $("#responseXml").text("");
}

//////////////////////////////////////////
// 更新系
//////////////////////////////////////////
function UpdateIC9L20101(postParam) {
    Common.executePost(
        Main.GET_PARAM_ACTIONS.IC9L20101,
        GetTubSelectParam()
    ).done(function (data) {
        $("#IC9L20101").html(data);
        $("#IC9L20101").show();
        selectTub = "1";
    });
}

function UpdateIC9L20134(postParam) {
    Common.executePost(
        Main.GET_PARAM_ACTIONS.IC9L20134,
        GetTubSelectParam()
    ).done(function (data) {
        $("#IC9L20134").html(data);
        $("#IC9L20134").show();
        selectTub = "2";
    });
}

function UpdateIC9L20141(postParam) {
    Common.executePost(
        Main.GET_PARAM_ACTIONS.IC9L20141,
        GetTubSelectParam()
    ).done(function (data) {
        $("#IC9L20141").html(data);
        $("#IC9L20141").show();
        selectTub = "3";
    });
}

function UpdateIC9L20130(postParam) {
    Common.executePost(
        Main.GET_PARAM_ACTIONS.IC9L20130,
        GetTubSelectParam()
    ).done(function (data) {
        $("#IC9L20130").html(data);
        $("#IC9L20130").show();
        selectTub = "4";
    });
}

function UpdateIC9L20136(postParam) {
    Common.executePost(
        Main.GET_PARAM_ACTIONS.IC9L20136,
        GetTubSelectParam()
    ).done(function (data) {
        $("#IC9L20136").html(data);
        $("#IC9L20136").show();
        selectTub = "5";
    });
}

function UpdateIC9L20137(postParam) {
    Common.executePost(
        Main.GET_PARAM_ACTIONS.IC9L20137,
        GetTubSelectParam()
    ).done(function (data) {
        $("#IC9L20137").html(data);
        $("#IC9L20137").show();
        selectTub = "6";
    });
}

function UpdateIC9L09701(postParam) {
    Common.executePost(
        Main.GET_PARAM_ACTIONS.IC9L09701,
        GetTubSelectParam()
    ).done(function (data) {
        $("#IC9L09701").html(data);
        $("#IC9L09701").show();
        selectTub = "7";
    });
}

function UpdateIC9L09702(postParam) {
    Common.executePost(
        Main.GET_PARAM_ACTIONS.IC9L09702,
        GetTubSelectParam()
    ).done(function (data) {
        $("#IC9L09702").html(data);
        $("#IC9L09702").show();
        selectTub = "8";
    });
}

//////////////////////////////////////////
// 送信系
//////////////////////////////////////////
function SendIC9L20101(postParam) {
    // パラメータ情報取得
    Common.executePost(
        Main.SEND_ACTIONS.IC9L20101,
        postParam
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#responseXml").text(data.Message);
        }
    });
}

function SendIC9L20134(postParam) {
    // パラメータ情報取得
    Common.executePost(
        Main.SEND_ACTIONS.IC9L20134,
        postParam
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#responseXml").text(data.Message);
        }
    });
}

function SendIC9L20141(postParam) {
    // パラメータ情報取得
    Common.executePost(
        Main.SEND_ACTIONS.IC9L20141,
        postParam
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#responseXml").text(data.Message);
        }
    });
}

function SendIC9L20130(postParam) {
    // パラメータ情報取得
    Common.executePost(
        Main.SEND_ACTIONS.IC9L20130,
        postParam
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#responseXml").text(data.Message);
        }
    });
}

function SendIC9L20136(postParam) {
    // パラメータ情報取得
    Common.executePost(
        Main.SEND_ACTIONS.IC9L20136,
        postParam
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#responseXml").text(data.Message);
        }
    });
}

function SendIC9L20137(postParam) {
    // パラメータ情報取得
    Common.executePost(
        Main.SEND_ACTIONS.IC9L20137,
        postParam
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#responseXml").text(data.Message);
        }
    });
}

function SendIC9L09701(postParam) {
    // パラメータ情報取得
    Common.executePost(
        Main.SEND_ACTIONS.IC9L09701,
        postParam
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#responseXml").text(data.Message);
        }
    });
}

function SendIC9L09702(postParam) {
    // パラメータ情報取得
    Common.executePost(
        Main.SEND_ACTIONS.IC9L09702,
        postParam
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#responseXml").text(data.Message);
        }
    });
}

//////////////////////////////////////////
// XML生成系
//////////////////////////////////////////

function CreateXmlIC9L20101() {
    var param = {
        CdKaisya: $(".commom-active").find(".Commom-CdKaisya").val(),
        CdTenpo: $(".commom-active").find(".Commom-CdTenpo").val(),
        CdHanbaiten: $(".commom-active").find(".Commom-CdHanbaiten").val(),
        CdKamera: $("#IC9L20101-CdKamera").val(),
        NoRikush: $("#IC9L20101-NoRikush").val(),
        NoSyasyu: $("#IC9L20101-NoSyasyu").val(),
        NoGyotai: $("#IC9L20101-NoGyotai").val(),
        NoSeiri: $("#IC9L20101-NoSeiri").val(),
        KbSyasyu: $("#IC9L20101-KbSyasyu").val(),
        KbInOut: $("#IC9L20101-KbInOut").val(),
        VclPicNm: $("#IC9L20101-VclPicNm").val()
    };

    // パラメータ情報取得
    Common.executePost(
        Main.CREATE_XML_ACTIONS.IC9L20101,
        param
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#requestXml").text(data.Message);
        }
    });
}

function CreateXmlIC9L20134() {

    var param = {
        CdKaisya: $(".commom-active").find(".Commom-CdKaisya").val(),
        CdTenpo: $(".commom-active").find(".Commom-CdTenpo").val(),
        CdNotifyVisit: $("#IC9L20134-CdNotifyVisit option:selected").text(),
        CdWelcomeStaff: $("#IC9L20134-CdWelcomeStaff").val(),
        MjWelcomeStaff: $("#IC9L20134-MjWelcomeStaff").val(),
        FgCancel: $("#IC9L20134-FgCancel").val()
    };

    // パラメータ情報取得
    Common.executePost(
        Main.CREATE_XML_ACTIONS.IC9L20134,
        param
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#requestXml").text(data.Message);
        }
    });
}

function CreateXmlIC9L20141() {
    var param = {
        CdKaisya: $(".commom-active").find(".Commom-CdKaisya").val(),
        CdTenpo: $(".commom-active").find(".Commom-CdTenpo").val(),
        CdNotifyVisit: $("#IC9L20141-CdNotifyVisit option:selected").text(),
        CdRaitenMokuteki: $("#IC9L20141-CdRaitenMokuteki option:selected").text(),
        MjRaitenMokuteki: $("#IC9L20141-MjRaitenMokuteki option:selected").text(),
        KbGaisyutu: $("#IC9L20141-KbGaisyutu option:selected").val(),
        DdModori: $("#IC9L20141-DdModori").val(),
        TmModori: $("#IC9L20141-TmModori").val(),
        CdSntagyme: $("#IC9L20141-CdSntagyme").val()
    };

    // パラメータ情報取得
    Common.executePost(
        Main.CREATE_XML_ACTIONS.IC9L20141,
        param
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#requestXml").text(data.Message);
        }
    });
}

function CreateXmlIC9L20130() {
    var param = {
        CdKaisya: $(".commom-active").find(".Commom-CdKaisya").val(),
        CdTenpo: $(".commom-active").find(".Commom-CdTenpo").val(),
        CdHanbaiten: $(".commom-active").find(".Commom-CdHanbaiten").val(),
        IdKaoTouroku: $("#IC9L20130-IdKaoTouroku").val(),
        MjKaoImageBaseName: $("#IC9L20130-MjKaoImageBaseName").val(),
        MjKaoImageExt: $("#IC9L20130-MjKaoImageExt").val(),
        CameraCode: $("#IC9L20130-CameraCode").val(),
        GroupId: $("#IC9L20130-GroupId").val(),
        VerifyScore: $("#IC9L20130-VerifyScore").val()
    };
    // パラメータ情報取得
    Common.executePost(
        Main.CREATE_XML_ACTIONS.IC9L20130,
        param
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#requestXml").text(data.Message);
        }
    });
}

function CreateXmlIC9L20136() {
    var param = {
        CdKaisya: $(".commom-active").find(".Commom-CdKaisya").val(),
        CdTenpo: $(".commom-active").find(".Commom-CdTenpo").val()
    };
    // パラメータ情報取得
    Common.executePost(
        Main.CREATE_XML_ACTIONS.IC9L20136,
        param
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#requestXml").text(data.Message);
        }
    });
}

function CreateXmlIC9L20137() {
    var param = {
        CdKaisya: $(".commom-active").find(".Commom-CdKaisya").val(),
        CdTenpo: $(".commom-active").find(".Commom-CdTenpo").val(),
        IdKaoTouroku: $("#IC9L20137-IdKaoTouroku").val(),
        IdCustomer: $("#IC9L20137-IdCustomer").val(),
        IdNonNotification: $("#IC9L20137-IdNonNotification").val(),
        IdKaoTuuti: $("#IC9L20137-IdKaoTuuti").val(),
        ResultCode: $("#IC9L20137-ResultCode").val()
    };

    // パラメータ情報取得
    Common.executePost(
        Main.CREATE_XML_ACTIONS.IC9L20137,
        param
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#requestXml").text(data.Message);
        }
    });
}

function CreateXmlIC9L09701() {
    var param = {
        CdKaisya: $(".commom-active").find(".Commom-CdKaisya").val(),
        CdTenpo: $(".commom-active").find(".Commom-CdTenpo").val(),
        CdCstmr: $("#IC9L09701-CdCstmr").val(),
        CdOkyaku: $("#IC9L09701-CdOkyaku").val(),
        CdRtt: $("#IC9L09701-CdRtt").val(),
        MjOnseiMemo: $("#IC9L09701-MjOnseiMemo").val(),
        CdStaff: $("#IC9L09701-CdStaff").val(),
        DtToroku: $("#IC9L09701-DtToroku").val()
    };

    // パラメータ情報取得
    Common.executePost(
        Main.CREATE_XML_ACTIONS.IC9L09701,
        param
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#requestXml").text(data.Message);
        }
    });
}

function CreateXmlIC9L09702() {
    var param = {
        CdKaisya: $(".commom-active").find(".Commom-CdKaisya").val(),
        CdTenpo: $(".commom-active").find(".Commom-CdTenpo").val(),
        CdCstmr: $("#IC9L09702-CdCstmr").val(),
        CdOkyaku: $("#IC9L09702-CdOkyaku").val(),
        CdRtt: $("#IC9L09702-CdRtt").val(),
        DtSyutoku: $("#IC9L09702-DtSyutoku").val()
    };

    // パラメータ情報取得
    Common.executePost(
        Main.CREATE_XML_ACTIONS.IC9L09702,
        param
    ).done(function (data) {
        if (data.ResultCode != "0") {
            alert(data.Message);
        }
        else {
            $("#requestXml").text(data.Message);
        }
    });
}