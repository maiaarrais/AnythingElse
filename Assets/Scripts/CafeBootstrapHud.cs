using UnityEngine;
namespace AnythingElse
{
    // Screen overlay only: no scene objects, camera or gameplay state are styled here.
    public sealed partial class CafeBootstrap
    {
        bool showEncounterMenu,showCafeMenu,showReflection;
        Texture2D hudRound;
        GUIStyle hudCard,hudButton;
        readonly Color hudCream=new Color(1f,.96f,.89f,1f);
        readonly Color hudInk=new Color(.25f,.28f,.23f);
        readonly Color hudSage=new Color(.39f,.52f,.42f);
        readonly Color hudBlush=new Color(.92f,.81f,.71f);
        GUIStyle HudText(int size,bool bold=false)
        {return new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=bold?FontStyle.Bold:FontStyle.Normal,alignment=TextAnchor.MiddleLeft,normal={textColor=hudInk},hover={textColor=hudInk},active={textColor=hudInk},focused={textColor=hudInk}};}
        void PrepareHud()
        {
            if(hudRound!=null)return;
            const int size=48,radius=14;hudRound=new Texture2D(size,size,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                float dx=x-Mathf.Clamp(x,radius,size-1-radius),dy=y-Mathf.Clamp(y,radius,size-1-radius);
                pixels[y*size+x]=new Color(1,1,1,Mathf.Clamp01(radius+.5f-Mathf.Sqrt(dx*dx+dy*dy)));
            }
            hudRound.SetPixels(pixels);hudRound.Apply();
            hudCard=new GUIStyle{normal={background=hudRound},border=new RectOffset(radius,radius,radius,radius)};
            hudButton=new GUIStyle(GUI.skin.button){border=new RectOffset(radius,radius,radius,radius),fontSize=12,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,padding=new RectOffset(8,8,3,3)};
            hudButton.normal.background=hudButton.hover.background=hudButton.active.background=hudButton.focused.background=hudRound;
        }
        void Card(Rect rect,Color color)
        {
            Color previous=GUI.color;GUI.color=color;
            if(rect.width<28 || rect.height<28)GUI.DrawTexture(rect,hudRound,ScaleMode.StretchToFill,true);
            else GUI.Box(rect,GUIContent.none,hudCard);
            GUI.color=previous;
        }
        bool HudButton(Rect rect,string label,Color background,bool lightText=false,string tooltip="")
        {
            Color previous=GUI.backgroundColor;
            GUI.backgroundColor=rect.Contains(Event.current.mousePosition)?Color.Lerp(background,Color.white,.12f):background;
            Color ink=lightText?Color.white:hudInk;
            hudButton.normal.textColor=hudButton.hover.textColor=hudButton.active.textColor=hudButton.focused.textColor=ink;
            bool clicked=GUI.Button(rect,new GUIContent(label,tooltip),hudButton);GUI.backgroundColor=previous;return clicked;
        }
        void Cup(float x,float y,float scale,Color color)
        {
            Card(new Rect(x+12*scale,y+5*scale,8*scale,9*scale),color);
            Card(new Rect(x+14*scale,y+7*scale,4*scale,5*scale),hudCream);
            Card(new Rect(x,y+3*scale,15*scale,15*scale),color);
            Card(new Rect(x-1*scale,y+20*scale,19*scale,2*scale),color);
        }
        void OnGUI()
        {
            if(encounter==null)return;PrepareHud();
            float factor=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*factor)*.5f,(Screen.height-720*factor)*.5f,0),Quaternion.identity,Vector3.one*factor);
            var voice=GetComponent<CustomerVoiceBridge>();
            Card(new Rect(22,22,168,44),hudCream);Cup(36,30,.95f,hudSage);
            GUI.Label(new Rect(66,25,122,35),"little café ▾",HudText(17,true));
            if(GUI.Button(new Rect(22,22,168,44),new GUIContent("","Menu and prices"),GUIStyle.none))showCafeMenu=!showCafeMenu;
            GUI.enabled=CanChooseCustomer;
            if(HudButton(new Rect(200,26,120,36),SelectedCustomer.Name+"  ▾",hudCream))showCustomerPicker=!showCustomerPicker;
            GUI.enabled=true;
            if(Shift!=null)
            {
                if(Shift.Running)
                {
                    Card(new Rect(988,22,218,44),hudCream);
                    for(int i=0;i<Mathf.Min(Shift.Day.Goal,7);i++)Cup(1002+i*23,33,.7f,i<Shift.Day.Served?hudSage:hudBlush);
                    GUI.Label(new Rect(1156,27,50,33),Shift.Day.Served+" / "+Shift.Day.Goal,HudText(14,true));
                }
                else
                {
                    GUI.enabled=CanChangeVoice;
                    if(HudButton(new Rect(1070,22,136,44),Shift.InPractice?"Start shift":"New shift",hudSage,true))Shift.StartDay();
                    GUI.enabled=true;
                }
            }
            if(HudButton(new Rect(1216,22,42,44),"···",hudCream,false,"Shift & encounter options"))showEncounterMenu=!showEncounterMenu;
            DrawReceipt();
            var payment=GetComponent<CafePayment>();var service=GetComponent<CafeServiceStation>();
            if(payment!=null && payment.CanRefund)
            {if(HudButton(new Rect(490,590,300,42),"Return "+OrderTicket.Money(encounter.Ticket.RefundDueCents)+"   [R]",hudSage,true))payment.RefundPayment();}
            else if(payment!=null && payment.CanCollect)
            {if(HudButton(new Rect(490,590,300,42),"Collect "+OrderTicket.Money(encounter.Ticket.TotalCents)+"   [P]",hudSage,true))payment.CollectPayment();}
            if(service!=null && service.CanPrepare)
            {if(HudButton(new Rect(490,590,300,42),"Prepare coffee   [B]",hudSage,true))service.PrepareCoffee();}
            else if(service!=null && service.Preparing)
            {Card(new Rect(490,590,300,42),hudCream);GUI.Label(new Rect(505,596,270,30),"Preparing coffee…",HudText(15,true));}
            if(service!=null && service.CanServe)
            {if(HudButton(new Rect(490,590,300,42),"Hand over coffee   [E]",hudSage,true))service.ServeCoffee();}
            Card(new Rect(430,650,420,38),hudCream);
            bool speaking=voice!=null && (voice.InputPausedForCustomer || voice.CustomerAudioLevel>.001f);
            Card(new Rect(446,665,8,8),speaking?hudBlush:hudSage);
            string status="Ready when you are";
            if(Shift!=null && Shift.Day.Phase==CafeDayPhase.BetweenCustomers)status="Next guest · "+Mathf.CeilToInt(Mathf.Max(0,Shift.Day.NextArrivalAt-Time.unscaledTime))+"s";
            else if(Shift!=null && Shift.Running && !Shift.CanTalk)status=SelectedCustomer.Name+" is arriving";
            else if(Shift!=null && !Shift.InPractice && !Shift.Running)status=Shift.Day.GoalReached?"Lovely shift!":"Shift finished";
            else if(voice!=null && voice.SessionActive)status=!voice.IsConnected?"Connecting…":speaking?"Customer speaking":"Your turn";
            GUI.Label(new Rect(468,655,190,28),status,HudText(13));
            float level=voice==null?0:voice.MicrophoneMeterLevel;
            for(int i=0;i<4;i++)Card(new Rect(628+i*5,670-(i%2)*3,3,5+(i%2)*6),level>(i+1)*.15f?hudSage:hudBlush);
            GUI.enabled=voice!=null && (voice.SessionActive || Shift==null || Shift.CanTalk);
            if(HudButton(new Rect(662,655,92,28),voice!=null && voice.SessionActive?"Disconnect":"Talk",hudSage,true))
            {if(voice.SessionActive)voice.StopVoice();else ConnectCustomerVoice(Shift==null || Shift.InPractice);}
            GUI.enabled=true;
            if(HudButton(new Rect(762,655,76,28),showVoiceSettings?"Close":"Audio",hudBlush))showVoiceSettings=!showVoiceSettings;
            bool error=encounter.Status.StartsWith("Could not connect:") || encounter.Status.StartsWith("Voice error:") || encounter.Status.StartsWith("Voice disconnected:");
            if(error){Card(new Rect(350,548,580,42),hudCream);GUI.Label(new Rect(366,554,548,30),"Connection issue — open Audio for details",HudText(13,true));}
            DrawVoiceSettings(voice);
            DrawEncounterMenu();
            if(showCustomerPicker && CanChooseCustomer)
            {
                Card(new Rect(200,72,246,CustomerProfiles.All.Count*37+14),hudCream);
                for(int i=0;i<CustomerProfiles.All.Count;i++)
                    if(HudButton(new Rect(208,79+i*37,230,31),CustomerProfiles.All[i].Name+" · "+CustomerProfiles.All[i].Label,hudCream))ChooseCustomer(i);
            }
            DrawCafeMenu();
            DrawLearningReflection();
            DrawDevelopmentChecks();
        }
        void DrawCafeMenu()
        {
            if(!showCafeMenu)return;
            Card(new Rect(360,112,560,340),hudCream);
            GUI.Label(new Rect(382,130,330,30),"Made with a little love",HudText(20,true));
            if(HudButton(new Rect(826,130,72,28),"Close",hudBlush))showCafeMenu=false;
            GUI.Label(new Rect(382,174,240,22),"DRINK",HudText(11,true));
            GUI.Label(new Rect(650,174,80,22),"SMALL",HudText(11,true));
            GUI.Label(new Rect(734,174,80,22),"MEDIUM",HudText(11,true));
            GUI.Label(new Rect(820,174,80,22),"LARGE",HudText(11,true));
            for(int i=0;i<CafeMenu.Drinks.Count;i++)
            {
                var drink=CafeMenu.Drinks[i];float y=204+i*34;
                GUI.Label(new Rect(382,y,260,26),drink.Name,HudText(15,true));
                GUI.Label(new Rect(650,y,80,26),OrderTicket.Money(drink.Small),HudText(14));
                GUI.Label(new Rect(734,y,80,26),OrderTicket.Money(drink.Small+50),HudText(14));
                GUI.Label(new Rect(820,y,80,26),OrderTicket.Money(drink.Small+100),HudText(14));
            }
            GUI.Label(new Rect(382,382,510,22),"Regular or nonfat milk · No milk for americano or drip",HudText(12));
            GUI.Label(new Rect(382,406,510,22),"Iced: latte, americano & drip · Options included in the price",HudText(12));
        }
        void DrawLearningReflection()
        {
            if(!showReflection || LearningReview==null || LearningReview.LastReview==null)return;
            var review=LearningReview.LastReview;
            Card(new Rect(315,170,650,385),hudCream);
            GUI.Label(new Rect(339,190,490,30),"A moment to reflect · "+review.Name,HudText(19,true));
            if(HudButton(new Rect(858,190,82,29),"Close",hudBlush))showReflection=false;
            var wrap=HudText(14);wrap.wordWrap=true;
            GUI.Label(new Rect(339,239,600,42),review.Result+" · "+review.Priority,wrap);
            GUI.Label(new Rect(339,291,600,62),"At first: “"+Excerpt(review.Before)+"”",wrap);
            GUI.Label(new Rect(339,365,600,62),"At the end: “"+Excerpt(review.After)+"”",wrap);
            GUI.Label(new Rect(339,448,600,68),"What mattered to this customer?\nHow did your explanation affect the exchange?\nWhat changed after service, or after they decided to leave?",wrap);
        }
        static string Excerpt(string value){value=(value??"").Replace("\n"," ").Trim();return value.Length>155?value.Substring(0,152)+"…":value;}
        void DrawReceipt()
        {
            var ticket=encounter.Ticket;
            if(ticket.Drink=="" && ticket.Outcome!="left" && !ticket.Served)return;
            Card(new Rect(1062,88,196,194),hudCream);
            Card(new Rect(1148,82,24,10),hudBlush);
            int number=Shift!=null && Shift.CustomerNumber>0?Shift.CustomerNumber:1;
            GUI.Label(new Rect(1078,100,164,22),"ORDER  "+number.ToString("000"),HudText(11,true));
            for(int i=0;i<15;i++)Card(new Rect(1078+i*11,129,6,1),hudBlush);
            GUI.Label(new Rect(1078,140,164,25),ticket.Drink==""?"No order":CafeMenu.Name(ticket.Drink),HudText(17,true));
            GUI.Label(new Rect(1078,169,88,22),ticket.Size==""?"Size?":char.ToUpper(ticket.Size[0])+ticket.Size.Substring(1),HudText(12));
            if(ticket.TotalCents>0)GUI.Label(new Rect(1164,165,78,28),OrderTicket.Money(ticket.TotalCents),HudText(17,true));
            GUI.Label(new Rect(1078,195,170,23),CafeMenu.TemperatureName(ticket.Temperature)+" · "+CafeMenu.MilkName(ticket.Milk),HudText(11));
            string label=ticket.RefundDueCents>0?"Refund "+OrderTicket.Money(ticket.RefundDueCents):ticket.Served?"Served · thank you!":ticket.Outcome=="left"?"No sale":ticket.Paid?"Paid":ticket.CanPay?"Payment due":"Choosing…";
            Card(new Rect(1078,235,164,29),hudBlush);GUI.Label(new Rect(1089,237,147,25),label,HudText(12,true));
        }
        void DrawEncounterMenu()
        {
            if(!showEncounterMenu)return;
            Card(new Rect(1038,74,220,272),hudCream);
            string result=Shift==null?"Encounter":Shift.Day.Served+" served · "+Shift.Day.Left+" left";
            GUI.Label(new Rect(1050,85,192,24),result,HudText(13,true));
            GUI.enabled=Shift==null || Shift.InPractice || (Shift.Running && Shift.CanTalk);
            if(HudButton(new Rect(1050,116,196,30),"Restart encounter",hudBlush))
            {if(Shift!=null && Shift.Running)Shift.RestartCustomer();else encounter.RestartEncounter();showEncounterMenu=false;}
            GUI.enabled=true;
            if(Shift!=null && Shift.Running)
            {if(HudButton(new Rect(1050,153,196,30),"End shift",hudCream)){Shift.EndDay();showEncounterMenu=false;}}
            else if(Shift!=null && !Shift.InPractice)
            {if(HudButton(new Rect(1050,153,196,30),"Practice",hudCream)){Shift.EnterPractice();showEncounterMenu=false;}}
            else
            {
                GUI.enabled=CanChooseCustomer && encounter.Ticket.Finished;
                if(HudButton(new Rect(1050,153,196,30),"Next guest",hudCream)){ChooseCustomer((customerIndex+1)%CustomerProfiles.All.Count);showEncounterMenu=false;}
                GUI.enabled=true;
            }
            if(HudButton(new Rect(1050,190,196,30),"Audio settings",hudCream)){showVoiceSettings=true;showEncounterMenu=false;}
            GUI.enabled=LearningReview!=null && LearningReview.LastReview!=null;
            if(HudButton(new Rect(1050,229,196,30),"Reflect on last guest",hudCream)){showReflection=true;showEncounterMenu=false;}
            GUI.enabled=true;
            GUI.enabled=!Application.isEditor;
            if(HudButton(new Rect(1050,266,196,30),"Quit app",hudBlush))
            {
                GetComponent<CustomerVoiceBridge>()?.StopVoice();
                Application.Quit();
            }
            GUI.enabled=true;
            if(HudButton(new Rect(1050,303,196,27),"Close",hudCream))showEncounterMenu=false;
        }
        void DrawVoiceSettings(CustomerVoiceBridge voice)
        {
            var small=new GUIStyle(GUI.skin.label){fontSize=14,wordWrap=true,normal={textColor=hudCream}};
            var quiet=new GUIStyle(small){fontSize=12};
            if(showVoiceSettings && voice!=null)
            {
                Panel(new Rect(24,190,960,420),new Color(.12f,.2f,.16f,.97f));
                GUILayout.BeginArea(new Rect(38,200,932,400));
                GUILayout.Label("VOICE SETTINGS",new GUIStyle(small){fontStyle=FontStyle.Bold});
                GUILayout.Label(encounter.Status,quiet);
                GUILayout.BeginHorizontal();GUI.enabled=!voice.SessionActive&&!voice.TestingMicrophone;
                if(GUILayout.Button("Input: "+voice.MicrophoneName,GUILayout.Width(340)))voice.NextMicrophone();
                if(GUILayout.Button("Refresh inputs",GUILayout.Width(120)))voice.RefreshMicrophones();
                if(GUILayout.Button("Test mic",GUILayout.Width(80)))voice.TestMicrophone();
                if(GUILayout.Button("Calibrate room",GUILayout.Width(115)))voice.CalibrateRoomNoise();
                GUI.enabled=true;
                if(GUILayout.Button("Test speakers",GUILayout.Width(120)))voice.PlaySpeakerTest();
                GUILayout.EndHorizontal();
                GUILayout.Label(MacMicrophonePermission.Status+" · "+voice.MicrophoneDiagnostic,quiet);
                GUILayout.Label("Microphone "+Meter(voice.MicrophoneMeterLevel,1f)+"    Customer audio "+Meter(voice.CustomerAudioLevel)+"    Recognized turns: "+voice.RecognizedTurns,quiet);
                GUILayout.Label(voice.TicketToolStatus+" · "+voice.ReplyTiming,quiet);
                voice.PreventSpeakerEcho=GUILayout.Toggle(voice.PreventSpeakerEcho,"Prevent speaker echo — wait until the customer finishes (turn off with headphones to interrupt)");
                voice.NoiseGateEnabled=GUILayout.Toggle(voice.NoiseGateEnabled,"Microphone noise gate — reduce quiet background noise");
                GUILayout.BeginHorizontal();
                GUILayout.Label("Threshold "+voice.NoiseThresholdDb.ToString("0")+" dB",GUILayout.Width(125));
                voice.NoiseThresholdDb=GUILayout.HorizontalSlider(voice.NoiseThresholdDb,-65f,-20f,GUILayout.Width(220));
                GUILayout.Label(voice.NoiseGateStatus,quiet);
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();GUILayout.Label("Agent ID",GUILayout.Width(70));agentId=GUILayout.TextField(agentId);GUILayout.EndHorizontal();
                showCaptions=GUILayout.Toggle(showCaptions,"Show conversation captions");
                if(showCaptions)
                {
                    transcriptScroll=GUILayout.BeginScrollView(transcriptScroll,GUILayout.Height(65));
                    GUILayout.Label("You: "+encounter.LastBarista,small);GUILayout.Label("Customer: "+encounter.LastCustomer,small);GUILayout.EndScrollView();
                }
                GUILayout.EndArea();
            }
        }
        void DrawDevelopmentChecks()
        {
            if(showDevelopmentChecks)
            {
                GUILayout.BeginArea(new Rect(1010,330,246,205),GUI.skin.box);
                GUILayout.Label("DEVELOPMENT ONLY");
                if(GUILayout.Button("Opening: latte, unknown size"))Apply("latte","","open","A latte, please. I start work in five minutes.");
                if(GUILayout.Button("Confirm small latte"))Apply("latte","small","accepted","A small latte, please.");
                if(GUILayout.Button("Accept small drip"))Apply("drip","small","accepted","Okay, a small drip coffee is fine.");
                if(GUILayout.Button("Customer leaves"))Apply("","","left","I can't wait. I'll leave it, thanks.");
                GUILayout.EndArea();
            }
        }
        void OnDestroy(){if(hudRound!=null)Destroy(hudRound);}
    }
}
