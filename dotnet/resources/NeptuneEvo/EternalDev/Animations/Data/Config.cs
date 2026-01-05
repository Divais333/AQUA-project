using NeptuneEvo.EternalDev.Animations.Classes;
using System;
using System.Collections.Generic;
using System.Text;
using GTANetworkAPI;
using Newtonsoft.Json;

namespace NeptuneEvo.EternalDev.Animations.Data
{
    public class AnimationsConfig
    {
        public static string Path => "animations.json";

        /// <summary>
        /// Ссылка на хранилище с треками
        /// </summary>
        [JsonProperty("music_url")]
        public string MusicUrl = "https://cdn.majestic-files.com/public/master/static/sounds/animations";

        /// <summary>
        /// Ссылка на хранилище с фото/видео
        /// </summary>
        [JsonProperty("picture_url")]
        public string PictureUrl = "https://cdn.majestic-files.com/public/master/static/animations";

        /// <summary>
        /// Дефолтное значение громкости музыки
        /// </summary>
        [JsonProperty("default_music_volume")]
        public int DefaultMusicVolume = 50;

        [JsonProperty("animations")]
        public AnimationCategoryData[] Animations = new AnimationCategoryData[]
        {
            new AnimationCategoryData(name: "Действия", type: "action", animations: new Dictionary<string, AnimationData>()
            {
                { "animations.list.handsUp", new AnimationData(dictionary: "random@mugging3", name: "handsup_standing_base", flag: 49, looped: true, price: 0)},
                { "animations.list.handsUp1", new AnimationData(dictionary: "anim@move_hostages@male", name: "male_idle", flag: 1, looped: true, price: 0)},
                { "animations.list.salute", new AnimationData(dictionary: "anim@mp_player_intincarsalutestd@ds@", name: "idle_a", flag: 49, looped: true, price: 0)},
                { "animations.list.salute1", new AnimationData(dictionary: "mp_player_int_uppersalute", name: "mp_player_int_salute", flag: 49, looped: true, price: 0)},
                { "animations.list.natMorPeh", new AnimationData(dictionary: "mp_player_intsalute", name: "mp_player_int_salute", flag: 1, looped: false, price: 0)},
                { "animations.list.search", new AnimationData(dictionary: "anim@gangops@morgue@table@", name: "player_search", flag: 49, looped: true, price: 0)},
                { "animations.list.whistle", new AnimationData(dictionary: "taxi_hail", name: "fp_hail_taxi", flag: 48, looped: false, price: 0)},
                { "animations.list.warmHands", new AnimationData(dictionary: "amb@world_human_stand_fire@male@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.waiting", new AnimationData(dictionary: "move_m@drunk@transitions", name: "slightly_to_idle", flag: 1, looped: true, price: 0)},
                { "animations.list.press", new AnimationData(dictionary: "amb@world_human_sit_ups@male@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.searchOnTheGround", new AnimationData(dictionary: "amb@world_human_bum_wash@male@high@idle_a", name: "idle_a", flag: 1, looped: true, price: 0)},
                { "animations.list.flapHends", new AnimationData(dictionary: "random@car_thief@victimpoints_ig_3", name: "arms_waving", flag: 1, looped: true, price: 0)},
                { "animations.list.inspect", new AnimationData(dictionary: "amb@medic@standing@kneel@enter", name: "enter", flag: 1, looped: true, price: 0)},
                { "animations.list.inspGround", new AnimationData(dictionary: "amb@code_human_police_investigate@idle_b", name: "idle_f", flag: 1, looped: true, price: 0)},
                { "animations.list.pant", new AnimationData(dictionary: "timetable@reunited@ig_2", name: "jimmy_base", flag: 1, looped: true, price: 0)},
                { "animations.list.pushUp", new AnimationData(dictionary: "amb@world_human_push_ups@male@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.kick", new AnimationData(dictionary: "anim@mp_freemode_return@f@fail", name: "fail_a", flag: 1, looped: true, price: 0)},
                { "animations.list.expect", new AnimationData(dictionary: "amb@code_human_police_investigate@idle_a", name: "idle_a", flag: 1, looped: true, price: 0)},
                { "animations.list.shrug", new AnimationData(dictionary: "gestures@m@standing@casual", name: "gesture_what_soft", flag: 1, looped: false, price: 0)},
                { "animations.list.showTwoFingers", new AnimationData(dictionary: "amb@code_human_in_car_mp_actions@v_sign@bodhi@rps@base", name: "idle_a", flag: 49, looped: true, price: 0)},
                { "animations.list.pointFinger", new AnimationData(dictionary: "gestures@m@standing@casual", name: "gesture_point", flag: 48, looped: true, price: 0)},
                { "animations.list.putInMouth", new AnimationData(dictionary: "mp_player_int_uppersmoke", name: "mp_player_int_smoke_enter", flag: 1, looped: true, price: 0)},
                { "animations.list.prayer", new AnimationData(dictionary: "pro_mcs_7_concat-0", name: "cs_priest_dual-0", flag: 48, looped: true, price: 0)},
                { "animations.list.drum", new AnimationData(dictionary: "amb@code_human_in_car_mp_actions@dance@bodhi@ps@base", name: "idle_a_fp", flag: 1, looped: true, price: 0)},
                { "animations.list.rubPalms", new AnimationData(dictionary: "amb@world_human_cop_idles@female@idle_b", name: "idle_d", flag: 1, looped: true, price: 0)},
                { "animations.list.rubPalms1", new AnimationData(dictionary: "move_action@p_m_one@unarmed@idle@variations", name: "idle_a", flag: 1, looped: true, price: 0)},
                { "animations.list.rubNeck", new AnimationData(dictionary: "amb@world_human_cop_idles@female@idle_a", name: "idle_c", flag: 1, looped: true, price: 0)},
                { "animations.list.rubAss", new AnimationData(dictionary: "anim@heists@team_respawn@respawn_02", name: "heist_spawn_02_ped_d", flag: 1, looped: false, price: 0)},
                { "animations.list.wash", new AnimationData(dictionary: "mp_safehouseshower@male@", name: "male_shower_idle_d", flag: 1, looped: true, price: 0)},
                { "animations.list.nervLookAround", new AnimationData(dictionary: "amb@world_human_guard_patrol@male@idle_a", name: "idle_b", flag: 1, looped: true, price: 0)},
                { "animations.list.pickInHands", new AnimationData(dictionary: "amb@prop_human_movie_studio_light@idle_a", name: "idle_a", flag: 1, looped: true, price: 0)},
                { "animations.list.waveFinger", new AnimationData(dictionary: "gestures@m@standing@casual", name: "gesture_i_will", flag: 48, looped: false, price: 0)},
                { "animations.list.tackleBelly", new AnimationData(dictionary: "rcmpaparazzo1", name: "idle", flag: 1, looped: true, price: 0)},
                { "animations.list.tackleHeart", new AnimationData(dictionary: "rcmfanatic1out_of_breath", name: "p_zero_tired_01", flag: 49, looped: true, price: 0)},
                { "animations.list.tss", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@shush", name: "shush", flag: 1, looped: false, price: 0)},
                { "animations.list.lyingBlow", new AnimationData(dictionary: "anim@heists@ornate_bank@hostages@hit", name: "player_melee_long_pistol_a", flag: 1, looped: false, price: 0)},
                { "animations.list.washFace", new AnimationData(dictionary: "missfam2_washing_face", name: "michael_washing_face", flag: 1, looped: true, price: 0)},
                { "animations.list.transmitOnRadio", new AnimationData(dictionary: "random@arrests", name: "generic_radio_chatter", flag: 49, looped: true, price: 0)},
                { "animations.list.wrtPaper", new AnimationData(dictionary: "amb@world_human_clipboard@male@idle_b", name: "idle_d", flag: 49, looped: true, price: 0)},
                { "animations.list.easyDance1", new AnimationData(dictionary: "amb@world_human_strip_watch_stand@male_a@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.easyDance2", new AnimationData(dictionary: "amb@world_human_strip_watch_stand@male_a@idle_a", name: "idle_c", flag: 1, looped: true, price: 0)},
                { "animations.list.easyDance3", new AnimationData(dictionary: "amb@world_human_strip_watch_stand@male_b@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.easyDance4", new AnimationData(dictionary: "amb@world_human_strip_watch_stand@male_c@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.wrtNotebook", new AnimationData(dictionary: "amb@medic@standing@timeofdeath@base", name: "base", flag: 1, looped: false, price: 0)},
                { "animations.list.washFace1", new AnimationData(dictionary: "amb@world_human_bum_wash@male@high@idle_a", name: "idle_a", flag: 1, looped: false, price: 0)},
                { "animations.list.drinkCoffee", new AnimationData(dictionary: "amb@world_human_leaning@female@coffee@base", name: "base", flag: 1, looped: false, price: 0)},
                { "animations.list.copInThrong", new AnimationData(dictionary: "amb@code_human_police_crowd_control@idle_a", name: "idle_a", flag: 1, looped: true, price: 0)},
                { "animations.list.layBum", new AnimationData(dictionary: "amb@lo_res_idles@", name: "world_human_bum_slumped_left_lo_res_base", flag: 1, looped: true, price: 0)},
                { "animations.list.lean", new AnimationData(dictionary: "amb@prop_human_bum_shopping_cart@male@idle_a", name: "idle_a", flag: 1, looped: true, price: 0)},
            }),

            new AnimationCategoryData(name: "Позы", type: "pose", animations: new Dictionary<string, AnimationData>()
            {
                { "animations.list.sitOnChair1", new AnimationData(dictionary: "anim@amb@business@cfm@cfm_machine_no_work@", name: "transition_sleep_operator", flag: 1, looped: true, price: 0)},
                { "animations.list.sitOnChair2", new AnimationData(dictionary: "switch@michael@tv_w_kids", name: "001520_02_mics3_14_tv_w_kids_idle_mic", flag: 1, looped: true, price: 0)},
                { "animations.list.sitOnChair3", new AnimationData(dictionary: "mp_army_contact", name: "positive_a", flag: 1, looped: true, price: 0)},
                { "animations.list.sitOnChair4", new AnimationData(dictionary: "random@robbery", name: "sit_down_idle_01", flag: 1, looped: true, price: 0)},
                { "animations.list.sitOnChair5", new AnimationData(dictionary: "anim@amb@nightclub@peds@", name: "anim_heists_heist_safehouse_intro_phone_couch_female", flag: 1, looped: true, price: 0)},
                { "animations.list.sitOnChair6", new AnimationData(dictionary: "anim@amb@business@cfid@cfid_desk_no_work_bgen_chair_no_work@", name: "transition_sleep_lazyworker", flag: 1, looped: true, price: 0)},
                { "animations.list.sitOnSofa", new AnimationData(dictionary: "timetable@maid@couch@", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.expanding", new AnimationData(dictionary: "amb@code_human_in_car_mp_actions@v_sign@std@rds@base", name: "enter", flag: 1, looped: false, price: 0)},
                { "animations.list.handsToSide", new AnimationData(dictionary: "missfam5_yoga", name: "c1_pose", flag: 1, looped: true, price: 0)},
                { "animations.list.handsFeetToSide", new AnimationData(dictionary: "missfam5_yoga", name: "a2_pose", flag: 1, looped: true, price: 0)},
                { "animations.list.handsInSides", new AnimationData(dictionary: "amb@code_human_police_investigate@base", name: "base", flag: 49, looped: true, price: 0)},
                { "animations.list.handsInSides1", new AnimationData(dictionary: "amb@world_human_cop_idles@female@base", name: "base", flag: 49, looped: true, price: 0)},
                { "animations.list.foldHandsLookAround", new AnimationData(dictionary: "mp_corona@single_team", name: "single_team_intro_boss", flag: 1, looped: true, price: 0)},
                { "animations.list.foldHands", new AnimationData(dictionary: "mp_corona@single_team", name: "single_team_loop_boss", flag: 1, looped: true, price: 0)},
                { "animations.list.handsOverHead", new AnimationData(dictionary: "anim@heists@ornate_bank@hostages@cashier_b@", name: "flinch_loop_underfire", flag: 1, looped: true, price: 0)},
                { "animations.list.handsOverBack", new AnimationData(dictionary: "anim@miss@low@fin@vagos@", name: "idle_ped06", flag: 49, looped: true, price: 0)},
                { "animations.list.volchok", new AnimationData(dictionary: "random@peyote@fish", name: "wakeup_loop", flag: 1, looped: true, price: 0)},
                { "animations.list.runInPlace", new AnimationData(dictionary: "amb@world_human_jog_standing@male@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.runInPlaceWaggle", new AnimationData(dictionary: "amb@world_human_jog_standing@female@idle_a", name: "idle_a", flag: 1, looped: true, price: 0)},
                { "animations.list.lieOnSide", new AnimationData(dictionary: "amb@world_human_bum_slumped@male@laying_on_right_side@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.lieOnBelly", new AnimationData(dictionary: "amb@world_human_sunbathe@male@front@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.lieOnBack1", new AnimationData(dictionary: "missfbi1", name: "cpr_pumpchest_idle", flag: 1, looped: true, price: 0)},
                { "animations.list.lieOnBack2", new AnimationData(dictionary: "amb@world_human_sunbathe@male@back@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.lieOnBack3", new AnimationData(dictionary: "amb@world_human_sunbathe@male@back@idle_a", name: "idle_a", flag: 1, looped: true, price: 0)},
                { "animations.list.yoga", new AnimationData(dictionary: "missfam5_yoga", name: "a2_to_a3", flag: 1, looped: true, price: 0)},
                { "animations.list.posSecurity", new AnimationData(dictionary: "missfbi4mcs_2", name: "loop_sec_b", flag: 1, looped: true, price: 0)},
                { "animations.list.showBiceps", new AnimationData(dictionary: "amb@world_human_muscle_flex@arms_in_front@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.sit1", new AnimationData(dictionary: "anim@miss@low@fin@lamar@", name: "idle", flag: 2, looped: true, price: 0)},
                { "animations.list.sit3", new AnimationData(dictionary: "amb@medic@standing@tendtodead@enter", name: "enter", flag: 2, looped: true, price: 0)},
                { "animations.list.sit2", new AnimationData(dictionary: "amb@medic@standing@kneel@base", name: "base", flag: 2, looped: true, price: 0)},
                { "animations.list.cryMercy", new AnimationData(dictionary: "amb@code_human_cower@male@react_cowering", name: "base_front", flag: 1, looped: true, price: 0)},
                { "animations.list.warmUp", new AnimationData(dictionary: "timetable@tracy@ig_5@idle_b", name: "idle_d", flag: 1, looped: true, price: 0)},
                { "animations.list.foldHands2", new AnimationData(dictionary: "rcmme_amanda1", name: "stand_loop_cop", flag: 49, looped: true, price: 0)},
                { "animations.list.arnold", new AnimationData(dictionary: "amb@world_human_muscle_flex@arms_in_front@idle_a", name: "idle_b", flag: 1, looped: false, price: 0)},
                { "animations.list.standWall1", new AnimationData(dictionary: "amb@world_human_leaning@female@wall@back@holding_elbow@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.standWall2", new AnimationData(dictionary: "amb@world_human_leaning@female@wall@back@holding_elbow@idle_a", name: "idle_a", flag: 1, looped: true, price: 0)},
                { "animations.list.standWall3", new AnimationData(dictionary: "amb@world_human_leaning@male@wall@back@hands_together@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.standWall4", new AnimationData(dictionary: "amb@world_human_leaning@male@wall@back@legs_crossed@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.standWall5", new AnimationData(dictionary: "amb@world_human_leaning@male@wall@back@foot_up@react_shock", name: "front", flag: 1, looped: true, price: 0)},
                { "animations.list.standWall6", new AnimationData(dictionary: "amb@world_human_leaning@male@wall@back@hands_together@idle_b", name: "idle_e", flag: 1, looped: true, price: 0)},
                { "animations.list.standWall7", new AnimationData(dictionary: "amb@world_human_leaning@male@wall@back@legs_crossed@idle_a", name: "idle_c", flag: 1, looped: true, price: 0)},
                { "animations.list.standWall8", new AnimationData(dictionary: "amb@world_human_leaning@male@wall@back@smoking@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.chillGaz1", new AnimationData(dictionary: "amb@world_human_picnic@male@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.chillGaz2", new AnimationData(dictionary: "amb@world_human_picnic@male@idle_a", name: "idle_a", flag: 1, looped: true, price: 0)},
                { "animations.list.chillGaz3", new AnimationData(dictionary: "rcm_barry3", name: "barry_3_sit_loop", flag: 1, looped: true, price: 0)},
                { "animations.list.sunbathe", new AnimationData(dictionary: "amb@world_human_sunbathe@female@back@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.betterHand", new AnimationData(dictionary: "amb@world_human_muscle_flex@arms_in_front@idle_a", name: "idle_c", flag: 49, looped: true, price: 0)},
                { "animations.list.waveHand", new AnimationData(dictionary: "amb@world_human_car_park_attendant@male@base", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.meditation", new AnimationData(dictionary: "rcmcollect_paperleadinout@", name: "meditiate_idle", flag: 1, looped: true, price: 0)},
                { "animations.list.chesatAss", new AnimationData(dictionary: "mp_player_int_upperarse_pick", name: "mp_player_int_arse_pick", flag: 49, looped: true, price: 0)},
                { "animations.list.posSecurity2", new AnimationData(dictionary: "rcmepsilonism8", name: "base_carrier", flag: 1, looped: true, price: 0)},
            }),
            new AnimationCategoryData(name: "Позитивные", type: "positive", animations: new Dictionary<string, AnimationData>()
            {
                { "animations.list.fingUp", new AnimationData(dictionary: "anim@mp_player_intincarthumbs_upbodhi@ds@", name: "enter_fp", flag: 1, looped: false, price: 0)},
                { "animations.list.jumpHappy1", new AnimationData(dictionary: "amb@world_human_cheering@female_a", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.jumpHappy2", new AnimationData(dictionary: "missmic_4premiere", name: "movie_prem_01_f_a", flag: 1, looped: true, price: 0)},
                { "animations.list.jumpHappy3", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@freakout", name: "freakout", flag: 1, looped: false, price: 0)},
                { "animations.list.gordSelf1", new AnimationData(dictionary: "mini@dartsoutro", name: "darts_outro_03_guy2", flag: 1, looped: false, price: 0)},
                { "animations.list.gordSelf2", new AnimationData(dictionary: "mini@dartsoutro", name: "darts_outro_01_guy1", flag: 1, looped: false, price: 0)},
                { "animations.list.uspokoit", new AnimationData(dictionary: "amb@code_human_police_crowd_control@idle_a", name: "idle_c", flag: 1, looped: false, price: 0)},
                { "animations.list.applause1", new AnimationData(dictionary: "missmic_4premiere", name: "movie_prem_02_f_a", flag: 49, looped: true, price: 0)},
                { "animations.list.applause2", new AnimationData(dictionary: "amb@world_human_cheering@male_e", name: "base", flag: 49, looped: true, price: 0)},
                { "animations.list.applause3", new AnimationData(dictionary: "amb@world_human_cheering@male_a", name: "base", flag: 1, looped: true, price: 0)},
                { "animations.list.airkiss", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@blow_kiss", name: "blow_kiss", flag: 49, looped: true, price: 0)},
                { "animations.list.kissPlayer", new AnimationData(dictionary: "mp_ped_interaction", name: "kisses_guy_b", flag: 1, looped: false, price: 0)},
                { "animations.list.bro", new AnimationData(dictionary: "anim@mp_player_intcelebrationmale@bro_love", name: "bro_love", flag: 49, looped: true, price: 0)},
                { "animations.list.fingersUp1", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@thumbs_up", name: "thumbs_up", flag: 1, looped: false, price: 0)},
                { "animations.list.fingersUp2", new AnimationData(dictionary: "anim@mp_player_intupperthumbs_up", name: "idle_a_fp", flag: 1, looped: true, price: 0)},
                { "animations.list.jeeEst", new AnimationData(dictionary: "anim@mp_point", name: "1st_person_high_blocked", flag: 1, looped: true, price: 0)},

            }),
            new AnimationCategoryData(name: "Негативные", type: "negative", animations: new Dictionary<string, AnimationData>()
            {
                { "animations.list.pickInNose", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@nose_pick", name: "nose_pick", flag: 1, looped: true, price: 0)},
                { "animations.list.refusal", new AnimationData(dictionary: "gestures@m@standing@casual", name: "gesture_nod_no_hard", flag: 48, looped: false, price: 0)},
                { "animations.list.skipHand", new AnimationData(dictionary: "taxi_hail", name: "forget_it", flag: 1, looped: false, price: 0)},
                { "animations.list.myatKulaki", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@knuckle_crunch", name: "knuckle_crunch", flag: 49, looped: false, price: 0)},
                { "animations.list.upset", new AnimationData(dictionary: "mini@dartsoutro", name: "darts_outro_03_guy1", flag: 1, looped: false, price: 0)},
                { "animations.list.krytitVisok", new AnimationData(dictionary: "anim@mp_parachute_outro@female@lose", name: "lose_loop", flag: 1, looped: false, price: 0)},
                { "animations.list.stupid", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@you_loco", name: "you_loco", flag: 1, looped: false, price: 0)},
                { "animations.list.handFace", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@face_palm", name: "face_palm", flag: 49, looped: false, price: 0)},
                { "animations.list.shootingGun1", new AnimationData(dictionary: "amb@world_human_superhero@male@space_pistol@idle_a", name: "idle_b", flag: 1, looped: false, price: 0)},
                { "animations.list.shootingGun2", new AnimationData(dictionary: "anim@deathmatch_intros@2hcombat_mgmale", name: "intro_male_mg_c", flag: 1, looped: false, price: 0)},
                { "animations.list.baseball", new AnimationData(dictionary: "anim@deathmatch_intros@melee@2h", name: "intro_male_melee_2h_b_gclub", flag: 1, looped: false, price: 0)},
                { "animations.list.stand", new AnimationData(dictionary: "anim@deathmatch_intros@unarmed", name: "intro_male_unarmed_b", flag: 1, looped: false, price: 0)},
                { "animations.list.rage", new AnimationData(dictionary: "oddjobs@towingangryidle_a", name: "idle_c", flag: 1, looped: true, price: 0)},
                { "animations.list.showFuck", new AnimationData(dictionary: "anim@mp_player_intupperfinger", name: "idle_a_fp", flag: 49, looped: true, price: 0)},
                { "animations.list.facepalm", new AnimationData(dictionary: "anim@mp_player_intcelebrationmale@face_palm", name: "face_palm", flag: 49, looped: true, price: 0)},
                { "animations.list.badger", new AnimationData(dictionary: "anim@mp_player_intcelebrationmale@cry_baby", name: "cry_baby", flag: 1, looped: false, price: 0)},
                { "animations.list.badger1", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@jazz_hands", name: "jazz_hands", flag: 1, looped: false, price: 0)},
                { "animations.list.badger2", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@thumb_on_ears", name: "thumb_on_ears", flag: 1, looped: false, price: 0)},
                { "animations.list.badger3", new AnimationData(dictionary: "anim@mp_player_intcelebrationmale@thumb_on_ears", name: "thumb_on_ears", flag: 1, looped: false, price: 0)},
                { "animations.list.ugrozhat", new AnimationData(dictionary: "anim@mp_player_intcelebrationmale@cut_throat", name: "cut_throat", flag: 1, looped: true, price: 0)},
                { "animations.list.krytitVisok2", new AnimationData(dictionary: "anim@mp_player_intcelebrationmale@you_loco", name: "you_loco", flag: 1, looped: true, price: 0)},
                { "animations.list.crazy", new AnimationData(dictionary: "anim@mp_player_intcelebrationmale@freakout", name: "freakout", flag: 1, looped: true, price: 0)},
                { "animations.list.stinks", new AnimationData(dictionary: "anim@mp_player_intcelebrationmale@stinker", name: "stinker", flag: 1, looped: true, price: 0)},
                { "animations.list.whatTheHeck", new AnimationData(dictionary: "amb@code_human_police_investigate@idle_a", name: "idle_c", flag: 1, looped: false, price: 0)},

            }),
            new AnimationCategoryData(name: "Танцы", type: "dances", animations: new Dictionary<string, AnimationData>()
            {
                { "animations.list.dj", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@dj", name: "dj", flag: 1, looped: true, price: 0)},
                { "animations.list.easyDance15", new AnimationData(dictionary: "misscarsteal4@toilet", name: "desperate_toilet_idle_a", flag: 1, looped: true, price: 0)},
                { "animations.list.lesgin", new AnimationData(dictionary: "special_ped@mountain_dancer@monologue_2@monologue_2a", name: "mnt_dnc_angel", flag: 1, looped: true, price: 0)},
                { "animations.list.hardBass", new AnimationData(dictionary: "anim@amb@casino@mini@dance@dance_solo@female@var_b@", name: "high_center", flag: 1, looped: true, price: 0)},
                { "animations.list.twerk", new AnimationData(dictionary: "switch@trevor@mocks_lapdance", name: "001443_01_trvs_28_idle_stripper", flag: 1, looped: true, price: 0)},
                { "animations.list.clap", new AnimationData(dictionary: "anim@amb@nightclub@djs@black_madonna@", name: "dance_a_loop_blamadon", flag: 1, looped: true, price: 0)},
                { "animations.list.dance1", new AnimationData(dictionary: "anim@amb@casino@mini@dance@dance_solo@female@var_a@", name: "high_center", flag: 1, looped: true, price: 0)},
                { "animations.list.dance2", new AnimationData(dictionary: "anim@amb@casino@mini@dance@dance_solo@female@var_a@", name: "high_center_up", flag: 1, looped: true, price: 0)},
                { "animations.list.dance3", new AnimationData(dictionary: "anim@amb@casino@mini@dance@dance_solo@female@var_a@", name: "med_center_up", flag: 1, looped: true, price: 0)},
                { "animations.list.dance4", new AnimationData(dictionary: "anim@amb@casino@mini@dance@dance_solo@female@var_a@", name: "med_left", flag: 1, looped: true, price: 0)},
                { "animations.list.dance5", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_facedj@", name: "hi_dance_facedj_09_v1_female^1", flag: 1, looped: true, price: 0)},
                { "animations.list.dance6", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_facedj@", name: "hi_dance_facedj_09_v2_female^1", flag: 1, looped: true, price: 0)},
                { "animations.list.dance7", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_facedj@", name: "hi_dance_facedj_09_v2_female^3", flag: 1, looped: true, price: 0)},
                { "animations.list.dance8", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_facedj@", name: "hi_dance_facedj_09_v2_male^2", flag: 1, looped: true, price: 0)},
                { "animations.list.dance9", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_facedj@", name: "hi_dance_facedj_09_v2_male^4", flag: 1, looped: true, price: 0)},
                { "animations.list.dance10", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_facedj@", name: "hi_dance_facedj_11_v1_female^3", flag: 1, looped: true, price: 0)},
                { "animations.list.dance11", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_facedj@", name: "hi_dance_facedj_11_v2_female^3", flag: 1, looped: true, price: 0)},
                { "animations.list.dance12", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_facedj@", name: "hi_dance_facedj_11_v2_male^5", flag: 1, looped: true, price: 0)},
                { "animations.list.dance13", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_facedj@", name: "hi_dance_facedj_15_v1_male^1", flag: 1, looped: true, price: 0)},
                { "animations.list.dance14", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_facedj@", name: "hi_dance_facedj_15_v2_female^3", flag: 1, looped: true, price: 0)},
                { "animations.list.dance15", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_facedj@", name: "hi_dance_facedj_17_v2_female^3", flag: 1, looped: true, price: 0)},
                { "animations.list.dance16", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_groups@", name: "hi_dance_crowd_09_v1_female^1", flag: 1, looped: true, price: 0)},
                { "animations.list.dance17", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_groups@", name: "hi_dance_crowd_09_v1_female^3", flag: 1, looped: true, price: 0)},
                { "animations.list.dance18", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_groups@", name: "hi_dance_crowd_09_v2_female^1", flag: 1, looped: true, price: 0)},
                { "animations.list.dance19", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_groups@", name: "hi_dance_crowd_09_v2_female^3", flag: 1, looped: true, price: 0)},
                { "animations.list.dance20", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_groups@", name: "hi_dance_crowd_11_v1_male^3", flag: 1, looped: true, price: 0)},
                { "animations.list.dance21", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_groups@", name: "hi_dance_crowd_15_v2_male^4", flag: 1, looped: true, price: 0)},
                { "animations.list.dance22", new AnimationData(dictionary: "anim@amb@nightclub@dancers@crowddance_groups@", name: "hi_dance_crowd_17_v2_female^2", flag: 1, looped: true, price: 0)},
                { "animations.list.dance23", new AnimationData(dictionary: "anim@amb@nightclub@lazlow@hi_dancefloor@", name: "crowddance_hi_11_handup_laz", flag: 1, looped: true, price: 0)},
                { "animations.list.dance24", new AnimationData(dictionary: "anim@amb@nightclub@lazlow@hi_podium@", name: "danceidle_hi_15_crazyrobot_laz", flag: 1, looped: true, price: 0)},
                { "animations.list.dance25", new AnimationData(dictionary: "anim@amb@nightclub@lazlow@hi_podium@", name: "danceidle_hi_17_smackthat_laz", flag: 1, looped: true, price: 0)},
                { "animations.list.dance26", new AnimationData(dictionary: "anim@amb@nightclub@lazlow@hi_podium@", name: "danceidle_hi_17_spiderman_laz", flag: 1, looped: true, price: 0)},
                { "animations.list.dance27", new AnimationData(dictionary: "anim@amb@nightclub@lazlow@hi_podium@", name: "danceidle_mi_17_crotchgrab_laz", flag: 1, looped: true, price: 0)},
                { "animations.list.dance28", new AnimationData(dictionary: "anim@amb@nightclub@lazlow@hi_railing@", name: "ambclub_09_mi_hi_bellydancer_laz", flag: 1, looped: true, price: 0)},
                { "animations.list.dance29", new AnimationData(dictionary: "anim@amb@nightclub@mini@dance@dance_solo@female@var_a@", name: "high_center", flag: 1, looped: true, price: 0)},
                { "animations.list.dance30", new AnimationData(dictionary: "anim@amb@nightclub@mini@dance@dance_solo@female@var_a@", name: "high_center_down", flag: 1, looped: true, price: 0)},
                { "animations.list.dance31", new AnimationData(dictionary: "anim@amb@nightclub@mini@dance@dance_solo@female@var_a@", name: "low_center_up", flag: 1, looped: true, price: 0)},
                { "animations.list.dance32", new AnimationData(dictionary: "anim@amb@nightclub@mini@dance@dance_solo@female@var_b@", name: "high_center_up", flag: 1, looped: true, price: 0)},
                { "animations.list.dance33", new AnimationData(dictionary: "anim@amb@nightclub@mini@dance@dance_solo@male@var_b@", name: "high_center_down", flag: 1, looped: true, price: 0)},
                { "animations.list.dance34", new AnimationData(dictionary: "misschinese2_crystalmazemcs1_cs", name: "dance_loop_tao", flag: 1, looped: true, price: 0)},
                { "animations.list.dance35", new AnimationData(dictionary: "misschinese2_crystalmazemcs1_ig", name: "dance_loop_tao", flag: 1, looped: true, price: 0)},
                { "animations.list.dance36", new AnimationData(dictionary: "move_clown@p_m_two_idles@", name: "fidget_short_dance", flag: 1, looped: true, price: 0)},
                { "animations.list.dance37", new AnimationData(dictionary: "rcmnigel1bnmt_1b", name: "dance_loop_tyler", flag: 1, looped: true, price: 0)},
                { "animations.list.dance38", new AnimationData(dictionary: "missfbi3_sniping", name: "dance_m_default", flag: 1, looped: true, price: 0)},
                { "animations.list.dance39", new AnimationData(dictionary: "anim@amb@nightclub@mini@dance@dance_solo@female@var_b@", name: "med_center", flag: 1, looped: true, price: 0)},
                { "animations.list.dance40", new AnimationData(dictionary: "anim@amb@casino@mini@dance@dance_solo@female@var_b@", name: "med_center", flag: 1, looped: true, price: 0)},
                { "animations.list.stripDance1", new AnimationData(dictionary: "anim@amb@nightclub@peds@", name: "mini_strip_club_lap_dance_ld_girl_a_song_a_p1", flag: 1, looped: true, price: 0)},
                { "animations.list.stripDance2", new AnimationData(dictionary: "mini@strip_club@lap_dance@ld_girl_a_song_a_p2", name: "ld_girl_a_song_a_p2_f", flag: 1, looped: true, price: 0)},
                { "animations.list.stripDance3", new AnimationData(dictionary: "mp_am_stripper", name: "lap_dance_girl", flag: 1, looped: true, price: 0)},
                { "animations.list.stripDance4", new AnimationData(dictionary: "mini@strip_club@private_dance@part2", name: "priv_dance_p2", flag: 1, looped: true, price: 0)},
                { "animations.list.stripDance5", new AnimationData(dictionary: "mini@strip_club@private_dance@part3", name: "priv_dance_p3", flag: 1, looped: true, price: 0)},
                { "animations.list.stripDance6", new AnimationData(dictionary: "oddjobs@assassinate@multi@yachttarget@lapdance", name: "yacht_ld_f", flag: 1, looped: true, price: 0)},
                { "animations.list.stripDance7", new AnimationData(dictionary: "mp_safehouse", name: "lap_dance_girl", flag: 1, looped: true, price: 0)},
                { "animations.list.stripDance8", new AnimationData(dictionary: "mini@strip_club@lap_dance_2g@ld_2g_p2", name: "ld_2g_p2_s1", flag: 1, looped: true, price: 0)},
                { "animations.list.stripDance9", new AnimationData(dictionary: "amb@world_human_prostitute@cokehead@idle_a", name: "idle_a", flag: 1, looped: true, price: 0)},
                { "animations.list.stripDance10", new AnimationData(dictionary: "amb@world_human_prostitute@cokehead@idle_a", name: "idle_b", flag: 1, looped: true, price: 0)},
                { "animations.list.stripDance11", new AnimationData(dictionary: "amb@world_human_prostitute@cokehead@idle_a", name: "idle_c", flag: 1, looped: true, price: 0)},
                { "animations.list.stripDance12", new AnimationData(dictionary: "mini@strip_club@lap_dance_2g@ld_2g_p1", name: "ld_2g_p1_s1", flag: 1, looped: true, price: 0)},
                { "animations.list.stripDance13", new AnimationData(dictionary: "mini@strip_club@lap_dance_2g@ld_2g_p1", name: "ld_2g_p1_s2", flag: 1, looped: true, price: 0)},
            }),
            new AnimationCategoryData(name: "Другое", type: "etc", animations: new Dictionary<string, AnimationData>()
            {
                { "animations.list.guitarist", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@air_guitar", name: "air_guitar", flag: 1, looped: false, price: 0)},
                { "animations.list.kachatMyshtsy", new AnimationData(dictionary: "anim@mp_player_intcelebrationmale@peace", name: "peace", flag: 1, looped: false, price: 0)},
                { "animations.list.chicken", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@chicken_taunt", name: "chicken_taunt", flag: 1, looped: false, price: 0)},
                { "animations.list.lomka", new AnimationData(dictionary: "creatures@rottweiler@melee@", name: "victim_takedown_from_front", flag: 1, looped: false, price: 0)},
                { "animations.list.rock", new AnimationData(dictionary: "amb@code_human_in_car_mp_actions@rock@bodhi@rps@base", name: "idle_a", flag: 48, looped: true, price: 0)},
                { "animations.list.rock2", new AnimationData(dictionary: "amb@code_human_in_car_mp_actions@rock@bodhi@rps@base", name: "idle_a", flag: 48, looped: true, price: 0)},
                { "animations.list.waveHands", new AnimationData(dictionary: "random@gang_intimidation@", name: "001445_01_gangintimidation_1_female_wave_loop", flag: 49, looped: true, price: 0)},
                { "animations.list.karate", new AnimationData(dictionary: "anim@mp_player_intcelebrationmale@karate_chops", name: "karate_chops", flag: 1, looped: true, price: 0)},
                { "animations.list.sexMale1", new AnimationData(dictionary: "misscarsteal2pimpsex", name: "pimpsex_punter", flag: 1, looped: true, price: 0)},
                { "animations.list.sexMale2", new AnimationData(dictionary: "misscarsteal2pimpsex", name: "shagloop_pimp", flag: 1, looped: true, price: 0)},
                { "animations.list.sexMale3", new AnimationData(dictionary: "rcmpaparazzo_2", name: "shag_loop_a", flag: 1, looped: true, price: 0)},
                { "animations.list.sexFemale1", new AnimationData(dictionary: "misscarsteal2pimpsex", name: "pimpsex_hooker", flag: 1, looped: true, price: 0)},
                { "animations.list.sexFemale2", new AnimationData(dictionary: "misscarsteal2pimpsex", name: "shagloop_hooker", flag: 1, looped: true, price: 0)},
                { "animations.list.sexFemale3", new AnimationData(dictionary: "rcmpaparazzo_2", name: "shag_loop_poppy", flag: 1, looped: true, price: 0)},
                { "animations.list.pullHands", new AnimationData(dictionary: "mp_player_int_upperwank", name: "mp_player_int_wank_01", flag: 49, looped: true, price: 0)},
                { "animations.list.trup", new AnimationData(dictionary: "anim@melee@machete@streamed_core@", name: "victim_front_takedown", flag: 1, looped: false, price: 0)},
                { "animations.list.photographer", new AnimationData(dictionary: "anim@mp_player_intcelebrationfemale@photography", name: "photography", flag: 1, looped: false, price: 0)},
            }),
            new AnimationCategoryData(name: "Эксклюзивные", type: "exclusive", animations: new Dictionary<string, AnimationData>()
            {
                { "animations.list.BlindingLights", new AnimationData(dictionary: "majestic_animations", name: "blinding_lights", flag: 1, looped: false, price: 3500, music: "blinding_lights")},
                { "animations.list.BoogieDown", new AnimationData(dictionary: "majestic_animations", name: "boogie_down", flag: 1, looped: true, price: 3500, music: "boogie_down")},
                { "animations.list.KneeSlapper", new AnimationData(dictionary: "majestic_animations", name: "cowboy_dance", flag: 1, looped: true, price: 3500, music: "knee_slapper")},
                { "animations.list.Crossbounce", new AnimationData(dictionary: "majestic_animations", name: "crossbounce", flag: 1, looped: true, price: 3500, music: "crossbounce")},
                { "animations.list.DiscoFever", new AnimationData(dictionary: "majestic_animations", name: "disco_dance", flag: 1, looped: true, price: 3500, music: "disco_fever")},
                { "animations.list.DontStartNow", new AnimationData(dictionary: "majestic_animations", name: "dont_start_now", flag: 1, looped: true, price: 3500, music: "dont_start_now")},
                { "animations.list.Floss", new AnimationData(dictionary: "majestic_animations", name: "floss_dance", flag: 1, looped: true, price: 3500, music: "floss")},
                { "animations.list.Fresh", new AnimationData(dictionary: "majestic_animations", name: "fresh", flag: 1, looped: true, price: 3500, music: "fresh")},
                { "animations.list.GangnamStyle", new AnimationData(dictionary: "majestic_animations", name: "gangnam_style", flag: 33, looped: true, price: 3500, music: "gangnam_style")},
                { "animations.list.HeartRizon", new AnimationData(dictionary: "majestic_animations", name: "i_heart_you", flag: 1, looped: false, price: 3500)},
                { "animations.list.JabbaSwitchway", new AnimationData(dictionary: "majestic_animations", name: "jabba_switchway", flag: 1, looped: true, price: 3500, music: "jabba_switchway")},
                { "animations.list.TheMacarena", new AnimationData(dictionary: "majestic_animations", name: "macarena", flag: 1, looped: true, price: 3500, music: "macarena")},
                { "animations.list.LastForever", new AnimationData(dictionary: "majestic_animations", name: "last_forever", flag: 1, looped: true, price: 3500, music: "last_forever", vipStatus: 9, pairAnimation: new List<AnimationData>()
                {
                    new AnimationData(dictionary: "majestic_animations", name: "last_forever_2", flag: 1, looped: true)
                })},
                { "animations.list.RideThePony", new AnimationData(dictionary: "majestic_animations", name: "ridethepony_v2", flag: 1, looped: true, price: 3500, music: "ride_the_pony")},
                { "animations.list.Rollie", new AnimationData(dictionary: "majestic_animations", name: "rollie", flag: 1, looped: true, price: 3500, music: "rollie")},
                { "animations.list.SaySo", new AnimationData(dictionary: "majestic_animations", name: "say_so", flag: 1, looped: true, price: 3500, music: "say_so")},
                { "animations.list.SignatureShuffle", new AnimationData(dictionary: "majestic_animations", name: "shuffle2", flag: 1, looped: true, price: 3500, music: "signature_shuffle")},
                { "animations.list.SquatKick", new AnimationData(dictionary: "majestic_animations", name: "squat_kick", flag: 1, looped: true, price: 3500, music: "squat_kick")},
                { "animations.list.StepItUp", new AnimationData(dictionary: "majestic_animations", name: "step_it_up", flag: 1, looped: false, price: 3500, music: "step_it_up")},
                { "animations.list.TheFlow", new AnimationData(dictionary: "majestic_animations", name: "the_flow", flag: 1, looped: true, price: 3500, music: "the_flow")},
                { "animations.list.TheRenegade", new AnimationData(dictionary: "majestic_animations_2", name: "renegade", flag: 1, looped: true, price: 3500, music: "the_renegade")},
                { "animations.list.Stuck", new AnimationData(dictionary: "majestic_animations_2", name: "stuck", flag: 1, looped: true, price: 3500, music: "stuck")},
                { "animations.list.PumpUpTheJam", new AnimationData(dictionary: "majestic_animations_2", name: "pump_up", flag: 1, looped: true, price: 3500, music: "pump_up")},
                { "animations.list.Socks", new AnimationData(dictionary: "majestic_animations_2", name: "socks", flag: 1, looped: true, price: 3500, music: "socks")},
                { "animations.list.MyWorld", new AnimationData(dictionary: "majestic_animations_2", name: "my_world", flag: 1, looped: true, price: 3500, music: "my_world", pairAnimation: new List<AnimationData>()
                {
                    new AnimationData(dictionary: "majestic_animations_7", name: "my_world_2", flag: 1, looped: true)
                })},
                { "animations.list.WakeUp", new AnimationData(dictionary: "majestic_animations_2", name: "wake_up", flag: 1, looped: true, price: 3500, music: "wake_up")},
                { "animations.list.OndaOnda", new AnimationData(dictionary: "majestic_animations_2", name: "onda", flag: 1, looped: true, price: 3500, music: "onda")},
                { "animations.list.GetGriddy", new AnimationData(dictionary: "majestic_animations_2", name: "gridy", flag: 33, looped: true, price: 3500, music: "get_griddy")},
                { "animations.list.HitIt", new AnimationData(dictionary: "majestic_animations_2", name: "hit_it", flag: 1, looped: true, price: 3500, music: "hit_it")},
                { "animations.list.LeaveTheDoorOpen", new AnimationData(dictionary: "majestic_animations_2", name: "leave_door_open", flag: 1, looped: true, price: 3500, music: "leave_door_open")},
                { "animations.list.ChickenWingIt", new AnimationData(dictionary: "majestic_animations_2", name: "chicken_wing", flag: 1, looped: true, price: 3500, music: "chicken_wing")},
                { "animations.list.Savage", new AnimationData(dictionary: "majestic_animations_2", name: "savage", flag: 1, looped: true, price: 3500, music: "savage")},
                { "animations.list.ElectroSwing", new AnimationData(dictionary: "majestic_animations_2", name: "electro_swing", flag: 1, looped: true, price: 3500, music: "electro_swing")},
                { "animations.list.Sprinkler", new AnimationData(dictionary: "majestic_animations_2", name: "sprinkler", flag: 1, looped: true, price: 3500, music: "sprinkler")},
                { "animations.list.Smeeze", new AnimationData(dictionary: "majestic_animations_3", name: "smeeze", flag: 1, looped: true, price: 3500, music: "smeeze")},
                { "animations.list.GoMufasa", new AnimationData(dictionary: "majestic_animations_3", name: "mufasa", flag: 33, looped: true, price: 3500, music: "mufasa")},
                { "animations.list.HeyNow", new AnimationData(dictionary: "majestic_animations_3", name: "hey_now", flag: 1, looped: true, price: 3500, music: "hey_now", pairAnimation: new List<AnimationData>()
                {
                    new AnimationData(dictionary: "majestic_animations_7", name: "hey_now_2", flag: 1, looped: true)
                })},
                { "animations.list.BuildUp", new AnimationData(dictionary: "majestic_animations_3", name: "build_up", flag: 1, looped: true, price: 3500, music: "build_up")},
                { "animations.list.TakeTheL", new AnimationData(dictionary: "majestic_animations_3", name: "take_the_l", flag: 1, looped: true, price: 3500, music: "take_the_l", vipStatus: 9)},
                { "animations.list.Breakdown", new AnimationData(dictionary: "majestic_animations", name: "hip_hop", flag: 1, looped: true, price: 3500, music: "breakdown")},
                { "animations.list.IAintAfraid", new AnimationData(dictionary: "majestic_animations_3", name: "i_aint_afraid", flag: 1, looped: true, price: 3500, music: "i_aint_afraid")},
                { "animations.list.GetGone", new AnimationData(dictionary: "majestic_animations_3", name: "get_gone", flag: 1, looped: true, price: 3500, music: "get_gone")},
                { "animations.list.MaximumBounce", new AnimationData(dictionary: "majestic_animations_3", name: "maximum_bounce", flag: 1, looped: true, price: 3500, music: "maximum_bounce")},
                { "animations.list.ILikeToMoveIt", new AnimationData(dictionary: "majestic_animations_3", name: "like_to_move", flag: 33, looped: true, price: 3500, music: "like_to_move")},
                { "animations.list.LeiltElomr", new AnimationData(dictionary: "majestic_animations_3", name: "leilt_elomr", flag: 1, looped: true, price: 3500, music: "leilt_elomr")},
                { "animations.list.Tidy", new AnimationData(dictionary: "majestic_animations_3", name: "tidy", flag: 1, looped: true, price: 3500, music: "tidy")},
                { "animations.list.BhangraBoogie", new AnimationData(dictionary: "majestic_animations_3", name: "bhangra_boogie", flag: 1, looped: true, price: 3500, music: "bhangra_boogie")},
                { "animations.list.OutWest", new AnimationData(dictionary: "majestic_animations_3", name: "out_west", flag: 1, looped: true, price: 3500, music: "out_west")},
                { "animations.list.ToosieSlide", new AnimationData(dictionary: "majestic_animations_3", name: "toosie_slide", flag: 1, looped: true, price: 3500, music: "toosie_slide")},
                { "animations.list.PullUp", new AnimationData(dictionary: "majestic_animations_3", name: "pull_up", flag: 1, looped: true, price: 3500, music: "pull_up")},
                { "animations.list.TheCraneKick", new AnimationData(dictionary: "majestic_animations_3", name: "the_crane_kick", flag: 1, looped: false, price: 3500, music: "the_crane_kick")},
                { "animations.list.BillyBounce", new AnimationData(dictionary: "majestic_animations_3", name: "billy_bounce", flag: 1, looped: true, price: 3500, music: "billy_bounce")},
                { "animations.list.ElectroShuffle", new AnimationData(dictionary: "majestic_animations_3", name: "electro_shuffle", flag: 1, looped: true, price: 3500, music: "electro_shuffle")},
                { "animations.list.WorkItOut", new AnimationData(dictionary: "majestic_animations_4", name: "work_it_out", flag: 1, looped: true, price: 3500, music: "work_it_out")},
                { "animations.list.Zany", new AnimationData(dictionary: "majestic_animations_2", name: "zany", flag: 1, looped: true, price: 3500, music: "zany")},
                { "animations.list.SmoothMoves", new AnimationData(dictionary: "majestic_animations_3", name: "smooth_moves", flag: 1, looped: true, price: 3500, music: "smooth_moves")},
                { "animations.list.Vivacious", new AnimationData(dictionary: "majestic_animations_4", name: "vivacious", flag: 1, looped: true, price: 3500, music: "vivacious")},
                { "animations.list.Hula", new AnimationData(dictionary: "majestic_animations_4", name: "hula", flag: 1, looped: true, price: 3500, music: "hula")},
                { "animations.list.TrueHeart", new AnimationData(dictionary: "majestic_animations_4", name: "true_heart", flag: 1, looped: true, price: 3500, music: "true_heart")},
                { "animations.list.Reanimated", new AnimationData(dictionary: "majestic_animations_4", name: "reanimated", flag: 1, looped: true, price: 3500, music: "reanimated")},
                { "animations.list.InDaParty", new AnimationData(dictionary: "majestic_animations_4", name: "in_da_party", flag: 33, looped: true, price: 3500, music: "in_da_party")},
                { "animations.list.BimBamBoom", new AnimationData(dictionary: "majestic_animations_4", name: "bim_bam_boom", flag: 1, looped: true, price: 3500, music: "bim_bam_boom")},
                { "animations.list.WannaSeeMe", new AnimationData(dictionary: "majestic_animations_4", name: "wanna_see_me", flag: 1, looped: true, price: 3500, music: "wanna_see_me")},
                { "animations.list.DynamicShuffle", new AnimationData(dictionary: "majestic_animations_4", name: "dynamic_shuffle", flag: 1, looped: true, price: 3500, music: "dynamic_shuffle")},
                { "animations.list.NeverGonna", new AnimationData(dictionary: "majestic_animations_4", name: "never_gonna", flag: 1, looped: true, price: 3500, music: "never_gonna")},
                { "animations.list.FrightFunk", new AnimationData(dictionary: "majestic_animations_4", name: "fright_funk", flag: 1, looped: true, price: 3500, music: "fright_funk")},
                { "animations.list.Jitterbug", new AnimationData(dictionary: "majestic_animations_4", name: "jitterbug", flag: 1, looped: true, price: 3500, music: "jitterbug")},
                { "animations.list.Infectious", new AnimationData(dictionary: "majestic_animations_4", name: "infectious", flag: 1, looped: true, price: 3500, music: "infectious")},
                { "animations.list.WhereIsMatt", new AnimationData(dictionary: "majestic_animations_4", name: "where_is_matt", flag: 1, looped: true, price: 3500, music: "where_is_matt")},
                { "animations.list.SavorTheW", new AnimationData(dictionary: "majestic_animations_4", name: "savor_the_w", flag: 1, looped: true, price: 3500, music: "savor_the_w")},
                { "animations.list.DanceTherapy", new AnimationData(dictionary: "majestic_animations_5", name: "dance_therapy", flag: 1, looped: true, price: 3500, music: "dance_therapy")},
                { "animations.list.Intensity", new AnimationData(dictionary: "majestic_animations_5", name: "intensity", flag: 1, looped: true, price: 3500, music: "intensity")},
                { "animations.list.RushinAround", new AnimationData(dictionary: "majestic_animations_5", name: "rushin_around", flag: 1, looped: true, price: 3500, music: "rushin_around")},
                { "animations.list.AdvancedMath", new AnimationData(dictionary: "majestic_animations_5", name: "advanced_math", flag: 1, looped: true, price: 3500, music: "advanced_math")},
                { "animations.list.BoldStance", new AnimationData(dictionary: "majestic_animations_5", name: "bold_stance", flag: 1, looped: true, price: 3500, music: "bold_stance")},
                { "animations.list.Freemix", new AnimationData(dictionary: "majestic_animations_5", name: "freemix", flag: 1, looped: true, price: 3500, music: "freemix")},
                { "animations.list.Extraterrestrial", new AnimationData(dictionary: "majestic_animations_5", name: "extraterrestrial", flag: 1, looped: true, price: 3500, music: "extraterrestrial")},
                { "animations.list.Crabby", new AnimationData(dictionary: "majestic_animations_5", name: "crabby", flag: 1, looped: true, price: 3500, music: "crabby")},
                { "animations.list.Lavish", new AnimationData(dictionary: "majestic_animations_5", name: "lavish", flag: 1, looped: true, price: 3500, music: "lavish")},
                { "animations.list.MimeTime", new AnimationData(dictionary: "majestic_animations_5", name: "mime_time", flag: 1, looped: true, price: 3500, music: "mime_time")},
                { "animations.list.TaiChi", new AnimationData(dictionary: "majestic_animations_5", name: "tai_chi", flag: 1, looped: true, price: 3500, music: "tai_chi")},
                { "animations.list.LilBounce", new AnimationData(dictionary: "majestic_animations_props", name: "hydraulics_player", flag: 33, looped: true, price: 3500, music: "lil_bounce", battlepass: true, propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "hydraulics_vehicle", dictionary: "majestic_animations_props", name: "hydraulics_vehicle", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    }
                )},
                { "animations.list.Daydream", new AnimationData(dictionary: "majestic_animations_5", name: "daydream", flag: 1, looped: true, price: 3500, music: "daydream")},
                { "animations.list.WorkIt", new AnimationData(dictionary: "majestic_animations_5", name: "work_it", flag: 1, looped: true, price: 3500, music: "work_it")},
                { "animations.list.Slick", new AnimationData(dictionary: "majestic_animations_5", name: "slick", flag: 1, looped: true, price: 3500, music: "slick")},
                { "animations.list.Bombastic", new AnimationData(dictionary: "majestic_animations_5", name: "bombastic", flag: 1, looped: true, price: 3500, music: "bombastic")},
                { "animations.list.ItsaVibe", new AnimationData(dictionary: "majestic_animations_5", name: "its_a_vibe", flag: 1, looped: true, price: 3500, music: "its_a_vibe")},
                { "animations.list.WuTangIsForever", new AnimationData(dictionary: "majestic_animations_5", name: "wutang_is_forever", flag: 1, looped: true, price: 3500, music: "wutang_is_forever")},
                { "animations.list.RootinTootin", new AnimationData(dictionary: "majestic_animations_5", name: "rootin_tootin", flag: 1, looped: false, price: 3500, music: "rootin_tootin")},
                { "animations.list.Triumphant", new AnimationData(dictionary: "majestic_animations_5", name: "triumphant", flag: 1, looped: true, price: 3500, music: "triumphant")},
                { "animations.list.LilDiplodoculus", new AnimationData(dictionary: "majestic_animations_props", name: "alfredo_player", flag: 33, looped: true, price: 3500, music: "lil_diplodoculus", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "alfredo_gadget", dictionary: "majestic_animations_props", name: "alfredo_gadget", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    }
                )},
                { "animations.list.Frolic", new AnimationData(dictionary: "majestic_animations_props", name: "layers_player", flag: 1, looped: true, price: 3500, music: "frolic", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "layers_gadget", dictionary: "majestic_animations_props", name: "layers_gadget_left", bone: 18905, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                        new AnimationPropsData(model: "layers_gadget", dictionary: "majestic_animations_props", name: "layers_gadget_right", bone: 57005, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.PhoneItIn", new AnimationData(dictionary: "majestic_animations_props", name: "epic_sax", flag: 1, looped: true, price: 3500, music: "phone_it_in", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "epic_sax", dictionary: "", name: "", bone: 18905, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.LlamaBell", new AnimationData(dictionary: "majestic_animations_props", name: "llama_cowbell", flag: 1, looped: true, price: 3500, music: "llama_bell", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "llama_cowbell", dictionary: "", name: "", bone: 18905, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                        new AnimationPropsData(model: "llama_stick", dictionary: "", name: "", bone: 57005, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.MajesticCoinFlip", new AnimationData(dictionary: "majestic_animations_props", name: "majestic_flipped", flag: 1, looped: false, price: 3500, music: "majestic_coinflip", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "majestic_coin", dictionary: "majestic_animations_props", name: "majestic_coin", bone: 57005, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.LilFloaticorn", new AnimationData(dictionary: "majestic_animations_props", name: "llama_float_player", flag: 33, looped: true, price: 3500, music: "lil_floaticorn", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "llama_float", dictionary: "majestic_animations_props", name: "llama_float", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.Glowsticks", new AnimationData(dictionary: "majestic_animations_props", name: "glowstick_dance", flag: 1, looped: true, price: 3500, music: "glowsticks", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "glowstick_prop", dictionary: "", name: "", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                        new AnimationPropsData(model: "glowstick_prop", dictionary: "", name: "", bone: 36029, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.ShakeItUp", new AnimationData(dictionary: "majestic_animations_props", name: "shake_dance", flag: 1, looped: true, price: 3500, music: "shake_it_up", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "shake_prop", dictionary: "", name: "", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                        new AnimationPropsData(model: "shake_prop", dictionary: "", name: "", bone: 36029, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.IslandVibes", new AnimationData(dictionary: "majestic_animations_props", name: "ukulele_dance", flag: 1, looped: true, price: 3500, music: "island_vibes", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "ukulele_prop", dictionary: "", name: "", bone: 36029, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.SnareSolo", new AnimationData(dictionary: "majestic_animations_props", name: "snare_solo_player", flag: 1, looped: true, price: 3500, music: "snare_solo", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "snare_solo", dictionary: "majestic_animations_props", name: "snare_solo", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.RockOut", new AnimationData(dictionary: "majestic_animations_props", name: "rock_out_player", flag: 1, looped: true, price: 3500, music: "rock_out", propsData: new List<AnimationPropsData>()
                    {
                       new AnimationPropsData(model: "guitar_walk", dictionary: "majestic_animations_props", name: "rock_out", bone: 18905, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.LilOctane", new AnimationData(dictionary: "majestic_animations_props", name: "rhyme_lock_player", flag: 33, looped: true, price: 3500, music: "lil_octane", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "rhyme_lock", dictionary: "majestic_animations_props", name: "rhyme_lock", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.Unicycle", new AnimationData(dictionary: "majestic_animations_props", name: "unicycle_gadget_player", flag: 33, looped: true, price: 3500, music: "unicycle", battlepass: true, propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "unicycle_gadget", dictionary: "majestic_animations_props", name: "unicycle_gadget", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.BannerWaves", new AnimationData(dictionary: "majestic_animations_props", name: "banner_flag_player", flag: 1, looped: true, price: 3500, propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "banner_flag_prop", dictionary: "", name: "", bone: 36029, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                        new AnimationPropsData(model: "prop_flag_majestic", dictionary: "", name: "", bone: 36029, new Vector3(0, 0, 1.65), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.BloominBouquet", new AnimationData(dictionary: "majestic_animations_props", name: "bouquet_hat_player", flag: 1, looped: false, price: 3500, music: "bloomin_bouquet", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "bouquet_hat", dictionary: "majestic_animations_props", name: "bouquet_hat", bone: 57005, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                        new AnimationPropsData(model: "bouquet_main", dictionary: "majestic_animations_props", name: "bouquet_hat", bone: 18905, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.LilMonster", new AnimationData(dictionary: "majestic_animations_props", name: "car_lifted_player", flag: 33, looped: true, price: 3500, music: "lil_monster", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "car_lifted", dictionary: "majestic_animations_props", name: "car_lifted", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.GuitarWalk", new AnimationData(dictionary: "majestic_animations_props", name: "guitar_walk_player", flag: 1, looped: true, price: 3500, music: "guitar_walk", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "guitar_walk", dictionary: "majestic_animations_props", name: "guitar_walk", bone: 18905, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.BestMates", new AnimationData(dictionary: "majestic_animations_6", name: "best_mates", flag: 1, looped: true, price: 3500, music: "best_mates")},
                { "animations.list.OnYourMarks", new AnimationData(dictionary: "majestic_animations_6", name: "on_your_marks", flag: 1, looped: false, price: 3500, music: "on_your_marks")},
                { "animations.list.LaidBackShuffle", new AnimationData(dictionary: "majestic_animations_6", name: "laid_back_shuffle", flag: 1, looped: true, price: 3500, music: "laid_back_shuffle")},
                { "animations.list.ThePolloDance", new AnimationData(dictionary: "majestic_animations_6", name: "pollo_dance", flag: 1, looped: true, price: 3500, music: "pollo_dance")},
                { "animations.list.Scenario", new AnimationData(dictionary: "majestic_animations_6", name: "scenario", flag: 1, looped: true, price: 3500, music: "scenario")},
                { "animations.list.BuckleUp", new AnimationData(dictionary: "majestic_animations_6", name: "buckle_up", flag: 1, looped: true, price: 3500, music: "buckle_up")},
                { "animations.list.ItsComplicated", new AnimationData(dictionary: "majestic_animations_6", name: "its_complicated", flag: 1, looped: true, price: 3500, music: "its_complicated")},
                { "animations.list.FreedomWheels", new AnimationData(dictionary: "majestic_animations_6", name: "freedom_wheels", flag: 1, looped: true, price: 3500, music: "freedom_wheels")},
                { "animations.list.EverybodyLovesMe", new AnimationData(dictionary: "majestic_animations_6", name: "everybody_loves_me", flag: 1, looped: true, price: 3500, music: "everybody_loves_me")},
                { "animations.list.Pirouette", new AnimationData(dictionary: "majestic_animations_6", name: "pirouette", flag: 1, looped: true, price: 3500, music: "pirouette")},
                { "animations.list.LazerBlast", new AnimationData(dictionary: "majestic_animations_6", name: "lazer_blast", flag: 1, looped: true, price: 3500, music: "lazer_blast")},
                { "animations.list.Poki", new AnimationData(dictionary: "majestic_animations_6", name: "poki", flag: 1, looped: true, price: 3500, music: "poki")},
                { "animations.list.Leapin", new AnimationData(dictionary: "majestic_animations_6", name: "leapin", flag: 1, looped: true, price: 3500, music: "leapin")},
                { "animations.list.WellRounded", new AnimationData(dictionary: "majestic_animations_6", name: "well_rounded", flag: 1, looped: true, price: 3500, music: "well_rounded")},
                { "animations.list.Flux", new AnimationData(dictionary: "majestic_animations_6", name: "flux", flag: 1, looped: true, price: 3500, music: "flux")},
                { "animations.list.Whirlwind", new AnimationData(dictionary: "majestic_animations_6", name: "whirlwind", flag: 1, looped: true, price: 3500, music: "whirlwind")},
                { "animations.list.Jamboree", new AnimationData(dictionary: "majestic_animations_6", name: "jamboree", flag: 1, looped: true, price: 3500, music: "jamboree")},
                { "animations.list.SlapHappy", new AnimationData(dictionary: "majestic_animations_6", name: "slap_happy", flag: 1, looped: true, price: 3500, music: "slap_happy")},
                { "animations.list.DreamFeet", new AnimationData(dictionary: "majestic_animations_6", name: "dream_feet", flag: 1, looped: true, price: 3500, music: "dream_feet")},
                { "animations.list.Switchstep", new AnimationData(dictionary: "majestic_animations_6", name: "switchstep", flag: 1, looped: true, price: 3500, music: "switchstep")},
                { "animations.list.Glitter", new AnimationData(dictionary: "majestic_animations_6", name: "glitter", flag: 1, looped: true, price: 3500, music: "glitter")},
                { "animations.list.SugarRush", new AnimationData(dictionary: "majestic_animations_6", name: "sugar_rush", flag: 1, looped: true, price: 3500, music: "sugar_rush")},
                { "animations.list.Twist", new AnimationData(dictionary: "majestic_animations_6", name: "twist", flag: 1, looped: true, price: 3500, music: "twist")},
                { "animations.list.Howl", new AnimationData(dictionary: "majestic_animations_6", name: "howl", flag: 1, looped: false, price: 3500, music: "howl")},
                { "animations.list.CrazyFeet", new AnimationData(dictionary: "majestic_animations_6", name: "crazy_feet", flag: 1, looped: true, price: 3500, music: "crazy_feet")},
                { "animations.list.HotMarat", new AnimationData(dictionary: "majestic_animations_6", name: "hot_marat", flag: 1, looped: true, price: 3500, music: "hot_marat")},
                { "animations.list.ShowStopper", new AnimationData(dictionary: "majestic_animations_6", name: "show_stopper", flag: 1, looped: true, price: 3500, music: "show_stopper")},
                { "animations.list.Boneless", new AnimationData(dictionary: "majestic_animations_6", name: "boneless", flag: 1, looped: true, price: 3500, music: "boneless")},
                { "animations.list.PopLock", new AnimationData(dictionary: "majestic_animations_6", name: "pop_lock", flag: 1, looped: true, price: 3500, music: "pop_lock")},
                { "animations.list.Steady", new AnimationData(dictionary: "majestic_animations_6", name: "steady", flag: 1, looped: true, price: 3500, music: "steady")},
                { "animations.list.Shimmer", new AnimationData(dictionary: "majestic_animations_6", name: "shimmer", flag: 1, looped: true, price: 3500, music: "shimmer")},
                { "animations.list.Springy", new AnimationData(dictionary: "majestic_animations_6", name: "springy", flag: 1, looped: true, price: 3500, music: "springy")},
                { "animations.list.FreeFlow", new AnimationData(dictionary: "majestic_animations_6", name: "free_flow", flag: 1, looped: true, price: 3500, music: "free_flow")},
                { "animations.list.Conga", new AnimationData(dictionary: "majestic_animations_6", name: "conga", flag: 1, looped: true, price: 3500, music: "conga")},
                { "animations.list.DeepEnd", new AnimationData(dictionary: "majestic_animations_6", name: "deep_end", flag: 1, looped: true, price: 3500, music: "deep_end")},
                { "animations.list.Pumpernickel", new AnimationData(dictionary: "majestic_animations_6", name: "pumpernickel", flag: 1, looped: true, price: 3500, music: "pumpernickel")},
                { "animations.list.Jubilation", new AnimationData(dictionary: "majestic_animations_6", name: "jubilation", flag: 1, looped: true, price: 3500, music: "jubilation")},
                { "animations.list.Jaywalking", new AnimationData(dictionary: "majestic_animations_6", name: "jaywalking", flag: 1, looped: true, price: 3500, music: "jaywalking")},
                { "animations.list.PeaceOut", new AnimationData(dictionary: "majestic_animations_6", name: "peace_out", flag: 1, looped: false, price: 3500, music: "peace_out")},
                { "animations.list.Hype", new AnimationData(dictionary: "majestic_animations_6", name: "hype", flag: 1, looped: true, price: 3500, music: "hype")},
                { "animations.list.OrangeJustice", new AnimationData(dictionary: "majestic_animations_6", name: "orange_justice", flag: 1, looped: true, price: 3500, music: "orange_justice")},
                { "animations.list.SwipeIt", new AnimationData(dictionary: "majestic_animations_6", name: "swipe_it", flag: 1, looped: true, price: 3500, music: "swipe_it")},
                { "animations.list.JumpAround", new AnimationData(dictionary: "majestic_animations_7", name: "jump_around", flag: 33, looped: true, price: 3500, music: "jump_around")},
                { "animations.list.MonsterMash", new AnimationData(dictionary: "majestic_animations_7", name: "monster_mash", flag: 1, looped: true, price: 3500, music: "monster_mash")},
                { "animations.list.FeelTheFlow", new AnimationData(dictionary: "majestic_animations_7", name: "feel_the_flow", flag: 1, looped: true, price: 3500, music: "feel_the_flow")},
                { "animations.list.Copines", new AnimationData(dictionary: "majestic_animations_7", name: "copines", flag: 1, looped: true, price: 3500, music: "copines")},
                { "animations.list.JiggleJiggle", new AnimationData(dictionary: "majestic_animations_7", name: "jiggle", flag: 1, looped: true, price: 3500, music: "jiggle")},
                { "animations.list.ForgetMeNot", new AnimationData(dictionary: "majestic_animations_7", name: "forget_me", flag: 1, looped: true, price: 3500, music: "forget_me_not")},
                { "animations.list.DrippinFlavor", new AnimationData(dictionary: "majestic_animations_7", name: "chilled", flag: 1, looped: true, price: 3500, music: "drippin_flavor")},
                { "animations.list.Distraction", new AnimationData(dictionary: "majestic_animations_7", name: "distraction", flag: 1, looped: true, price: 3500, music: "distraction")},
                { "animations.list.UCantCMe", new AnimationData(dictionary: "majestic_animations_7", name: "ucan_cme", flag: 1, looped: true, price: 3500, music: "ucan_cme")},
                { "animations.list.TacoTime", new AnimationData(dictionary: "majestic_animations_props", name: "taco_time", flag: 1, looped: true, price: 3500, music: "taco_time", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "prop_taco_01", dictionary: "", name: "", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                        new AnimationPropsData(model: "prop_taco_01", dictionary: "", name: "", bone: 36029, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.Snowshaker", new AnimationData(dictionary: "majestic_animations_props_2", name: "snowglobe", flag: 1, looped: false, price: 3500, music: "snowglobe", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_snowglobe_prop", dictionary: "majestic_animations_props_2", name: "snowglobe_prop", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                        new AnimationPropsData(model: "mj_snowflake", dictionary: "majestic_animations_props_2", name: "snowflake", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.RideAlong", new AnimationData(dictionary: "majestic_animations_props_2", name: "mj_sleigh_player", flag: 33, looped: true, price: 3500, music: "ride_along", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_sleigh_dlc", dictionary: "majestic_animations_props_2", name: "mj_sleigh_dlc", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                        new AnimationPropsData(model: "mj_sleigh", dictionary: "majestic_animations_props_2", name: "mj_sleigh", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.SingAlong", new AnimationData(dictionary: "majestic_animations_props_2", name: "sing_along_player", flag: 1, looped: true, price: 3500, music: "sing_along_1", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_sing_along", dictionary: "majestic_animations_props_2", name: "sing_along_prop", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                        new AnimationPropsData(model: "mj_snowflake", dictionary: "majestic_animations_props_2", name: "snowflake_2", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    }, pairAnimation: new List<AnimationData>()
                    {
                        new AnimationData(dictionary: "majestic_animations_props_2", name: "sing_along_player", flag: 1, looped: true, music: "sing_along_2", propsData: new List<AnimationPropsData>()
                        {
                            new AnimationPropsData(model: "mj_sing_along", dictionary: "majestic_animations_props_2", name: "sing_along_prop", bone: 0, offsetPosition: new Vector3(0, 0, 0), offsetRotation: new Vector3(0, 0, 0)),
                            new AnimationPropsData(model: "mj_snowflake", dictionary: "majestic_animations_props_2", name: "snowflake_2", bone: 0, offsetPosition: new Vector3(0, 0, 0), offsetRotation: new Vector3(0, 0, 0)),
                        }),
                        new AnimationData(dictionary: "majestic_animations_props_2", name: "sing_along_player", flag: 1, looped: true, music: "sing_along_3", propsData: new List<AnimationPropsData>()
                        {
                            new AnimationPropsData(model: "mj_sing_along", dictionary: "majestic_animations_props_2", name: "sing_along_prop", bone: 0, offsetPosition: new Vector3(0, 0, 0), offsetRotation: new Vector3(0, 0, 0)),
                            new AnimationPropsData(model: "mj_snowflake", dictionary: "majestic_animations_props_2", name: "snowflake_2", bone: 0, offsetPosition: new Vector3(0, 0, 0), offsetRotation: new Vector3(0, 0, 0)),
                        }),
                        new AnimationData(dictionary: "majestic_animations_props_2", name: "sing_along_player", flag: 1, looped: true, music: "sing_along_4", propsData: new List<AnimationPropsData>()
                        {
                            new AnimationPropsData(model: "mj_sing_along", dictionary: "majestic_animations_props_2", name: "sing_along_prop", bone: 0, offsetPosition: new Vector3(0, 0, 0), offsetRotation: new Vector3(0, 0, 0)),
                            new AnimationPropsData(model: "mj_snowflake", dictionary: "majestic_animations_props_2", name: "snowflake_2", bone: 0, offsetPosition: new Vector3(0, 0, 0), offsetRotation: new Vector3(0, 0, 0)),
                        }),
                    })
                },
                { "animations.list.Unwrapped", new AnimationData(dictionary: "majestic_animations_props_2", name: "unwrapped_player", flag: 1, looped: false, price: 3500, music: "unwrapped", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_unwrapped_prop", dictionary: "majestic_animations_props_2", name: "unwrapped_prop", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.DoubleUp", new AnimationData(dictionary: "majestic_animations_7", name: "double_up", flag: 1, looped: true, price: 3500, music: "double_up", pairAnimation: new List<AnimationData>()
                {
                    new AnimationData(dictionary: "majestic_animations_7", name: "double_up", flag: 1, looped: true)
                })},
                { "animations.list.Sway", new AnimationData(dictionary: "majestic_animations_7", name: "sway_1", flag: 1, looped: true, price: 3500, music: "sway", pairAnimation: new List<AnimationData>()
                {
                    new AnimationData(dictionary: "majestic_animations_7", name: "sway_2", flag: 1, looped: true)
                })},
                { "animations.list.ItsDynamite", new AnimationData(dictionary: "majestic_animations_7", name: "its_dynamite", flag: 1, looped: true, price: 3500, music: "its_dynamite", pairAnimation: new List<AnimationData>()
                {
                    new AnimationData(dictionary: "majestic_animations_7", name: "its_dynamite", flag: 1, looped: true)
                })},
                { "animations.list.MaYaHi", new AnimationData(dictionary: "majestic_animations_props_2", name: "mayahi_player", flag: 1, looped: true, price: 3500, music: "mayahi", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_mayahi_prop", dictionary: "majestic_animations_props_2", name: "mayahi_prop", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.JugBand", new AnimationData(dictionary: "majestic_animations_props_2", name: "jug", flag: 1, looped: true, price: 3500, music: "jug_1", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_jug", dictionary: "", name: "", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    },
                    pairAnimation: new List<AnimationData>()
                    {
                        new AnimationData(dictionary: "majestic_animations_props_2", name: "fiddle_player", flag: 1, looped: true, music: "jug_2", propsData: new List<AnimationPropsData>()
                        {
                            new AnimationPropsData(model: "mj_fiddle", dictionary: "majestic_animations_props_2", name: "fiddle_prop", bone: 0, offsetPosition: new Vector3(0, 0, 0), offsetRotation: new Vector3(0, 0, 0))
                        }),
                        new AnimationData(dictionary: "majestic_animations_props_2", name: "banjo_player", flag: 1, looped: true, music: "jug_3", propsData: new List<AnimationPropsData>()
                        {
                            new AnimationPropsData(model: "mj_banjo", dictionary: "majestic_animations_props_2", name: "banjo_prop", bone: 0, offsetPosition: new Vector3(0, 0, 0), offsetRotation: new Vector3(0, 0, 0))
                        }),
                        new AnimationData(dictionary: "majestic_animations_props_2", name: "guitar_player", flag: 1, looped: true, music: "jug_4", propsData: new List<AnimationPropsData>()
                        {
                            new AnimationPropsData(model: "mj_guitar", dictionary: "majestic_animations_props_2", name: "guitar_prop", bone: 0, offsetPosition: new Vector3(0, 0, 0), offsetRotation: new Vector3(0, 0, 0))
                        }),
                    }
                )},
                { "animations.list.GetSchwifty", new AnimationData(dictionary: "majestic_animations_props_2", name: "get_swifty_1", flag: 1, looped: true, price: 3500, music: "get_swifty", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_get_swifty_micro", dictionary: "", name: "", bone: 36029, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    },
                    pairAnimation: new List<AnimationData>() 
                    {
                        new AnimationData(dictionary: "majestic_animations_props_2", name: "get_swifty_2", flag: 1, looped: true, propsData: new List<AnimationPropsData>()
                        {
                            new AnimationPropsData(model: "mj_get_swifty_tambourine", dictionary: "", name: "", bone: 6286, offsetPosition: new Vector3(0, 0, 0), offsetRotation: new Vector3(0, 0, 0))
                        })
                    }
                )},
                { "animations.list.ShantyForASquad", new AnimationData(dictionary: "majestic_animations_props_2", name: "shanty", flag: 49, looped: true, price: 3500, music: "shanty_1", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_shanty", dictionary: "", name: "", bone: 36029, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    },
                    pairAnimation: new List<AnimationData>()
                    {
                        new AnimationData(dictionary: "majestic_animations_props_2", name: "shanty", flag: 49, looped: true, music: "shanty_2", propsData: new List<AnimationPropsData>()
                        {
                            new AnimationPropsData(model: "mj_shanty", dictionary: "", name: "", bone: 36029, offsetPosition: new Vector3(0, 0, 0), new Vector3(0, 0, 0))
                        }),
                        new AnimationData(dictionary: "majestic_animations_props_2", name: "shanty", flag: 49, looped: true, music: "shanty_3", propsData: new List<AnimationPropsData>()
                        {
                            new AnimationPropsData(model: "mj_shanty", dictionary: "", name: "", bone: 36029, offsetPosition: new Vector3(0, 0, 0), new Vector3(0, 0, 0))
                        }),
                        new AnimationData(dictionary: "majestic_animations_props_2", name: "shanty", flag: 49, looped: true, music: "shanty_4", propsData: new List<AnimationPropsData>()
                        {
                            new AnimationPropsData(model: "mj_shanty", dictionary: "", name: "", bone: 36029, offsetPosition: new Vector3(0, 0, 0), new Vector3(0, 0, 0))
                        }),
                    }
                )},
                { "animations.list.LilPrancer", new AnimationData(dictionary: "majestic_animations_props_2", name: "prancer_player", flag: 33, looped: true, price: 3500, music: "prancer", propsData: new List<AnimationPropsData>()
                    {
                         new AnimationPropsData(model: "mj_prancer", dictionary: "majestic_animations_props_2", name: "prancer_prop", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                         new AnimationPropsData(model: "mj_prancer_left", dictionary: "majestic_animations_props_2", name: "prancer_prop_left", bone: 36029, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                         new AnimationPropsData(model: "mj_prancer_right", dictionary: "majestic_animations_props_2", name: "prancer_prop_right", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.SlalomStyle", new AnimationData(dictionary: "majestic_animations_props_2", name: "slalom_player", flag: 33, allowSprint: true, looped: true, price: 3500, music: "slalom", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_slalom", dictionary: "majestic_animations_props_2", name: "slalom_prop_left", bone: 2108, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                        new AnimationPropsData(model: "mj_slalom", dictionary: "majestic_animations_props_2", name: "slalom_prop_right", bone: 20781, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.BounceWitIt", new AnimationData(dictionary: "majestic_animations_7", name: "bounce_wit_it", flag: 1, looped: true, price: 3500, music: "bounce_wit_it")},
                { "animations.list.DanceMonkey", new AnimationData(dictionary: "majestic_animations_7", name: "dance_monkey", flag: 1, looped: true, price: 3500, music: "dance_monkey")},
                { "animations.list.SideShuffle", new AnimationData(dictionary: "majestic_animations_8", name: "side_shuffle", flag: 1, looped: true, price: 3500, music: "side_shuffle")},
                { "animations.list.Flapper", new AnimationData(dictionary: "majestic_animations_8", name: "flapper", flag: 1, looped: true, price: 3500, music: "flapper")},
                { "animations.list.Vibin", new AnimationData(dictionary: "majestic_animations_8", name: "vibin", flag: 1, looped: true, price: 3500, music: "vibin")},
                { "animations.list.TheRobot", new AnimationData(dictionary: "majestic_animations_8", name: "the_robot", flag: 1, looped: true, price: 3500, music: "the_robot")},
                { "animations.list.GrooveJam", new AnimationData(dictionary: "majestic_animations_8", name: "groove_jam", flag: 1, looped: true, price: 3500, music: "groove_jam")},
                { "animations.list.Flamenco", new AnimationData(dictionary: "majestic_animations_8", name: "flamenco", flag: 1, looped: true, price: 3500, music: "flamenco")},
                { "animations.list.TheRickDance", new AnimationData(dictionary: "majestic_animations_8", name: "rick_dance", flag: 1, looped: true, price: 3500, music: "rick_dance")},
                { "animations.list.Crackdown", new AnimationData(dictionary: "majestic_animations_8", name: "crackdown", flag: 1, looped: true, price: 3500, music: "crackdown")},
                { "animations.list.PrimoMoves", new AnimationData(dictionary: "majestic_animations_8", name: "primo_moves", flag: 1, looped: true, price: 3500, music: "primo_moves")},
                { "animations.list.Balletic", new AnimationData(dictionary: "majestic_animations_8", name: "balletic", flag: 1, looped: true, price: 3500, music: "balletic")},
                { "animations.list.InfiniteDab", new AnimationData(dictionary: "majestic_animations_8", name: "infinite_dab", flag: 1, looped: true, price: 3500, music: "infinite_dab")},
                { "animations.list.HandSignals", new AnimationData(dictionary: "majestic_animations_8", name: "hand_signals", flag: 1, looped: true, price: 3500, music: "hand_signals")},
                { "animations.list.FancyFeet", new AnimationData(dictionary: "majestic_animations_8", name: "fancy_feet", flag: 1, looped: true, price: 3500, music: "fancy_feet")},
                { "animations.list.CleanGroove", new AnimationData(dictionary: "majestic_animations_8", name: "clean_groove", flag: 1, looped: true, price: 3500, music: "clean_groove")},
                { "animations.list.OldSchool", new AnimationData(dictionary: "majestic_animations_8", name: "old_school", flag: 1, looped: true, price: 3500, music: "old_school")},
                { "animations.list.Intdroducing", new AnimationData(dictionary: "majestic_animations_8", name: "introducing", flag: 1, looped: true, price: 3500, music: "introducing")},
                { "animations.list.SkaStraTerrestrial", new AnimationData(dictionary: "majestic_animations_8", name: "terrestrial", flag: 1, looped: true, price: 3500, music: "terrestrial")},
                { "animations.list.YoureAwesome", new AnimationData(dictionary: "majestic_animations_8", name: "youre_awesome", flag: 1, looped: false, price: 3500, music: "youre_awesome")},
                { "animations.list.CluckStrut", new AnimationData(dictionary: "majestic_animations_8", name: "cluck_strut", flag: 1, looped: true, price: 3500, music: "cluck_strut")},
                { "animations.list.Slitherin", new AnimationData(dictionary: "majestic_animations_8", name: "slitherin", flag: 1, looped: true, price: 3500, music: "slitherin")},
                { "animations.list.ItsGoTime", new AnimationData(dictionary: "majestic_animations_8", name: "its_go_time", flag: 1, looped: true, price: 3500, music: "its_go_time")},
                { "animations.list.GetFunky", new AnimationData(dictionary: "majestic_animations_8", name: "get_funky", flag: 1, looped: true, price: 3500, music: "get_funky")},
                { "animations.list.NanaNana", new AnimationData(dictionary: "majestic_animations_8", name: "nana_nana", flag: 1, looped: true, price: 3500, music: "nana_nana")},
                { "animations.list.SideHustle", new AnimationData(dictionary: "majestic_animations_8", name: "side_hustle", flag: 1, looped: true, price: 3500, music: "side_hustle")},
                { "animations.list.Droop", new AnimationData(dictionary: "majestic_animations_8", name: "droop", flag: 1, looped: true, price: 3500, music: "droop")},
                { "animations.list.MashedPotato", new AnimationData(dictionary: "majestic_animations_8", name: "mashed_potato", flag: 1, looped: true, price: 3500, music: "mashed_potato")},
                { "animations.list.Verve", new AnimationData(dictionary: "majestic_animations_8", name: "verve", flag: 1, looped: true, price: 3500, music: "verve")},
                { "animations.list.Gloss", new AnimationData(dictionary: "majestic_animations_8", name: "gloss", flag: 1, looped: true, price: 3500, music: "gloss")},
                { "animations.list.MyIdol", new AnimationData(dictionary: "majestic_animations_8", name: "my_idol", flag: 1, looped: true, price: 3500, music: "my_idol")},
                { "animations.list.PawsClaws", new AnimationData(dictionary: "majestic_animations_9", name: "paws_claws", flag: 1, looped: true, price: 3500, music: "paws_claws")},
                { "animations.list.RunningMan", new AnimationData(dictionary: "majestic_animations_9", name: "running_man", flag: 1, looped: true, price: 3500, music: "running_man")},
                { "animations.list.LivingLarge", new AnimationData(dictionary: "majestic_animations_9", name: "living_large", flag: 1, looped: true, price: 3500, music: "living_large")},
                { "animations.list.Hootenanny", new AnimationData(dictionary: "majestic_animations_9", name: "hootenanny", flag: 1, looped: true, price: 3500, music: "hootenanny")},
                { "animations.list.DirtbikeChallenge", new AnimationData(dictionary: "majestic_animations_9", name: "dirtbike_challenge", flag: 1, looped: true, price: 3500, music: "dirtbike_challenge")},
                { "animations.list.LunarParty", new AnimationData(dictionary: "majestic_animations_9", name: "lunar_party", flag: 1, looped: true, price: 3500, music: "lunar_party")},
                { "animations.list.TheLook", new AnimationData(dictionary: "majestic_animations_9", name: "the_look", flag: 1, looped: true, price: 3500, music: "the_look")},
                { "animations.list.Revel", new AnimationData(dictionary: "majestic_animations_9", name: "revel", flag: 1, looped: true, price: 3500, music: "revel")},
                { "animations.list.ImDiamond", new AnimationData(dictionary: "majestic_animations_9", name: "im_diamond", flag: 1, looped: true, price: 3500, music: "im_diamond")},
                { "animations.list.Hitchhiker", new AnimationData(dictionary: "majestic_animations_9", name: "hitchhiker", flag: 1, looped: true, price: 3500, music: "hitchhiker")},
                { "animations.list.Waterworks", new AnimationData(dictionary: "majestic_animations_9", name: "waterworks", flag: 1, looped: true, price: 3500, music: "waterworks")},
                { "animations.list.PickItUp", new AnimationData(dictionary: "majestic_animations_9", name: "pick_it_up", flag: 1, looped: true, price: 3500, music: "pick_it_up")},
                { "animations.list.CaliforniaGurls", new AnimationData(dictionary: "majestic_animations_9", name: "california_gurls", flag: 1, looped: true, price: 3500, music: "california_gurls")},
                { "animations.list.BBoomBBoom", new AnimationData(dictionary: "majestic_animations_9", name: "bboom_bboom", flag: 1, looped: true, price: 3500, music: "bboom_bboom")},
                { "animations.list.HangLooseCelebration", new AnimationData(dictionary: "majestic_animations_10", name: "hang_loose_celebration", flag: 1, looped: true, price: 3500, music: "hang_loose_celebration")},
                { "animations.list.Tootsee", new AnimationData(dictionary: "majestic_animations_10", name: "tootsee", flag: 1, looped: true, price: 3500, music: "tootsee")},
                { "animations.list.TheDanceLaroi", new AnimationData(dictionary: "majestic_animations_10", name: "the_dance_laroi", flag: 1, looped: true, price: 3500, music: "the_dance_laroi")},
                { "animations.list.DanceOff", new AnimationData(dictionary: "majestic_animations_10", name: "dance_off", flag: 1, looped: true, price: 3500, music: "dance_off")},
                { "animations.list.FishyFlourish", new AnimationData(dictionary: "majestic_animations_10", name: "fishy_flourish", flag: 1, looped: true, price: 3500, music: "fishy_flourish")},
                { "animations.list.Freestylin", new AnimationData(dictionary: "majestic_animations_10", name: "freestylin", flag: 1, looped: true, price: 3500, music: "freestylin")},
                { "animations.list.Glyphic", new AnimationData(dictionary: "majestic_animations_10", name: "glyphic", flag: 1, looped: true, price: 3500, music: "glyphic")},
                { "animations.list.Fandangle", new AnimationData(dictionary: "majestic_animations_10", name: "fandalangle", flag: 1, looped: true, price: 3500, music: "fandalangle")},
                { "animations.list.MarshWalk", new AnimationData(dictionary: "majestic_animations_10", name: "marsh_walk", flag: 1, looped: true, price: 3500, music: "marsh_walk")},
                { "animations.list.LazyShuffle", new AnimationData(dictionary: "majestic_animations_10", name: "lazy_shuffle", flag: 1, looped: true, price: 3500, music: "lazy_shuffle")},
                { "animations.list.Backstroke", new AnimationData(dictionary: "majestic_animations_10", name: "backstroke", flag: 1, looped: true, price: 3500, music: "backstroke")},
                { "animations.list.CrissCross", new AnimationData(dictionary: "majestic_animations_10", name: "criss_cross", flag: 1, looped: true, price: 3500, music: "criss_cross")},
                { "animations.list.PartyHips", new AnimationData(dictionary: "majestic_animations_10", name: "party_hips", flag: 1, looped: true, price: 3500, music: "party_hips")},
                { "animations.list.LlamaConga", new AnimationData(dictionary: "majestic_animations_10", name: "llama_conga", flag: 1, looped: true, price: 3500, music: "llama_conga")},
                { "animations.list.JumpingJacks", new AnimationData(dictionary: "majestic_animations_10", name: "juming_jacks", flag: 1, looped: true, price: 3500, music: "jumping_jacks")},
                { "animations.list.Shout", new AnimationData(dictionary: "majestic_animations_10", name: "shout", flag: 1, looped: true, price: 3500, music: "shout")},
                { "animations.list.Yay", new AnimationData(dictionary: "majestic_animations_10", name: "yay", flag: 1, looped: true, price: 3500, music: "yay")},
                { "animations.list.Forever", new AnimationData(dictionary: "majestic_animations_9", name: "forever", flag: 1, looped: true, price: 3500, music: "forever")},
                { "animations.list.TheMagicBomb", new AnimationData(dictionary: "majestic_animations_10", name: "the_magic_bomb", flag: 1, looped: true, price: 3500, music: "the_magic_bomb")},
                { "animations.list.RollNRock", new AnimationData(dictionary: "majestic_animations_10", name: "roll_n_rock", flag: 1, looped: true, price: 3500, music: "roll_n_rock")},
                { "animations.list.WarmUp", new AnimationData(dictionary: "majestic_animations_11", name: "warm_up", flag: 1, looped: true, price: 3500, music: "warm_up")},
                { "animations.list.GunslingerSmokeshow", new AnimationData(dictionary: "majestic_animations_11", name: "gungslinger_smokeshow", flag: 1, looped: true, price: 3500, music: "gungslinger_smokeshow")},
                { "animations.list.SweetShot", new AnimationData(dictionary: "majestic_animations_11", name: "sweet_shot", flag: 1, looped: true, price: 3500, music: "sweet_shot")},
                { "animations.list.VibrantVibin", new AnimationData(dictionary: "majestic_animations_11", name: "vibrant_vibin", flag: 1, looped: true, price: 3500, music: "vibrant_vibin")},
                { "animations.list.KoiDance", new AnimationData(dictionary: "majestic_animations_11", name: "koi_dance", flag: 1, looped: true, price: 3500, music: "koi_dance")},
                { "animations.list.TheQuickStyle", new AnimationData(dictionary: "majestic_animations_11", name: "quick_style", flag: 1, looped: true, price: 3500, music: "quick_style")},
                { "animations.list.MadeYouLook", new AnimationData(dictionary: "majestic_animations_11", name: "made_you_look", flag: 1, looped: true, price: 3500, music: "made_you_look")},
                { "animations.list.AskMe", new AnimationData(dictionary: "majestic_animations_11", name: "ask_me", flag: 1, looped: true, price: 3500, music: "ask_me")},
                { "animations.list.Komarovo", new AnimationData(dictionary: "majestic_animations_props_3", name: "atomic_synth_player", flag: 1, looped: true, price: 3500, music: "atomic_synth", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_atomic_synth", dictionary: "majestic_animations_props_3", name: "atomic_synth_prop", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.Sleds", new AnimationData(dictionary: "majestic_animations_props_2", name: "sled_player", flag: 33, looped: true, price: 3500, music: "sleds", battlepass: true, propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_sleigh_custom", dictionary: "majestic_animations_props_2", name: "sled_prop", bone: 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.RingItOn", new AnimationData(dictionary: "majestic_animations_props_3", name: "ring_it_on", flag: 1, looped: true, price: 3500, music: "ring_it_on", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_bell_ring_prop", dictionary: "", name: "", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                        new AnimationPropsData(model: "mj_bell_ring_prop", dictionary: "", name: "", bone: 36029, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.Boomin", new AnimationData(dictionary: "majestic_animations_props_3", name: "boombox_player", flag: 1, looped: true, price: 3500, music: "boomin", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "prop_boombox_01", dictionary: "", name: "", bone: 36029, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.BootsNCats", new AnimationData(dictionary: "majestic_animations_props_3", name: "boots_n_cats_player", flag: 1, looped: true, price: 3500, music: "boots_and_cats", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_microphone_prop", dictionary: "", name: "", bone: 36029, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.Rage", new AnimationData(dictionary: "majestic_animations_props_3", name: "mic_stand_player", flag: 1, looped: true, price: 3500, music: "rage", battlepass: true, propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_mic_stand", dictionary: "", name: "", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.IDeclare", new AnimationData(dictionary: "majestic_animations_props_3", name: "declare", flag: 1, looped: true, price: 3500, music: "declare", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_declare_prop", dictionary: "", name: "", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.RocketRodeo", new AnimationData(dictionary: "majestic_animations_props_3", name: "rocket_rodeo_player", flag: 1, looped: true, price: 3500, music: "rocket_rodeo", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_rocket_rodeo", dictionary: "", name: "", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.DrumMajor", new AnimationData(dictionary: "majestic_animations_props_3", name: "drum_major_player", flag: 1, looped: true, price: 3500, music: "drum_major", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_drum_major_stick", dictionary: "", name: "", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.PumpItUp", new AnimationData(dictionary: "majestic_animations_props_3", name: "pump_it_up", flag: 1, looped: true, price: 3500, battlepass: true, music: "pump_it_up", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_pump_mask", dictionary: "", name: "", bone: 12844, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.CheerUp", new AnimationData(dictionary: "majestic_animations_props_3", name: "cheer_up", flag: 1, looped: true, price: 3500, music: "cheer_up", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_cheer_up_prop", dictionary: "", name: "", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                        new AnimationPropsData(model: "mj_cheer_up_prop", dictionary: "", name: "", bone: 36029, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.EmpressFanDance", new AnimationData(dictionary: "majestic_animations_props_3", name: "empress_fan_dance", flag: 1, looped: true, price: 3500, music: "empress_fan_dance", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_declare_prop", dictionary: "", name: "", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.ManeraMir", new AnimationData(dictionary: "majestic_animations_dances_1", name: "manera", flag: 1, looped: true, price: 3500, music: "manera_mir")},
                { "animations.list.AirShredder", new AnimationData(dictionary: "majestic_animations_11", name: "air_shredder", flag: 1, looped: true, price: 3500, music: "air_shredder")},
                { "animations.list.CrazyBoy", new AnimationData(dictionary: "majestic_animations_11", name: "crazy_boy", flag: 1, looped: true, price: 3500, music: "crazy_boy")},
                { "animations.list.Fishin", new AnimationData(dictionary: "majestic_animations_11", name: "fishin", flag: 33, looped: true, price: 3500, music: "fishin")},
                { "animations.list.NinjaStyle", new AnimationData(dictionary: "majestic_animations_11", name: "ninja_style", flag: 1, looped: true, price: 3500, music: "ninja_style")},
                { "animations.list.TheWorm", new AnimationData(dictionary: "majestic_animations_11", name: "the_worm", flag: 1, looped: true, price: 3500, music: "the_worm")},
                { "animations.list.Wiggle", new AnimationData(dictionary: "majestic_animations_11", name: "wiggle", flag: 1, looped: true, price: 3500, music: "wiggle")},
                { "animations.list.StarPower", new AnimationData(dictionary: "majestic_animations_11", name: "star_power", flag: 1, looped: true, price: 3500, music: "star_power")},
                { "animations.list.Rambunctious", new AnimationData(dictionary: "majestic_animations_12", name: "rambunctious", flag: 1, looped: true, price: 3500, music: "rambunctious")},
                { "animations.list.Rawr", new AnimationData(dictionary: "majestic_animations_12", name: "rawr", flag: 1, looped: true, price: 3500, music: "rawr")},
                { "animations.list.FastFeet", new AnimationData(dictionary: "majestic_animations_12", name: "fast_feet", flag: 1, looped: true, price: 3500, music: "fast_feet")},
                { "animations.list.Capoeira", new AnimationData(dictionary: "majestic_animations_12", name: "capoeira", flag: 1, looped: true, price: 3500, music: "capoeira")},
                { "animations.list.Bobbin", new AnimationData(dictionary: "majestic_animations_12", name: "bobbin", flag: 1, looped: true, price: 3500, music: "bobbin")},
                { "animations.list.Overdrive", new AnimationData(dictionary: "majestic_animations_12", name: "overdrive", flag: 1, looped: true, price: 3500, music: "overdrive")},
                { "animations.list.Fanciful", new AnimationData(dictionary: "majestic_animations_12", name: "fanciful", flag: 33, looped: true, price: 3500, music: "fanciful")},
                { "animations.list.BunnyHop", new AnimationData(dictionary: "majestic_animations_12", name: "bunny_hop", flag: 33, looped: true, price: 3500, music: "bunny_hop")},
                { "animations.list.NoSweat", new AnimationData(dictionary: "majestic_animations_12", name: "no_sweat", flag: 1, looped: true, price: 3500, music: "no_sweat")},
                { "animations.list.WindmillFloss", new AnimationData(dictionary: "majestic_animations_12", name: "windmill_floss", flag: 1, looped: true, price: 3500, music: "windmill_floss")},
                { "animations.list.SwoleCat", new AnimationData(dictionary: "majestic_animations_12", name: "swole_cat", flag: 1, looped: true, price: 3500, music: "swole_cat")},
                { "animations.list.HeadBanger", new AnimationData(dictionary: "majestic_animations_12", name: "head_banger", flag: 1, looped: true, price: 3500, music: "head_banger")},
                { "animations.list.GetLoose", new AnimationData(dictionary: "majestic_animations_12", name: "get_loose", flag: 1, looped: true, price: 3500, music: "get_loose")},
                { "animations.list.Bully", new AnimationData(dictionary: "majestic_animations_12", name: "bully", flag: 1, looped: true, price: 3500, music: "bully")},
                { "animations.list.BringItAround", new AnimationData(dictionary: "majestic_animations_12", name: "bring_it_around", flag: 1, looped: true, price: 3500, music: "bring_it_around")},
                { "animations.list.SquareUp", new AnimationData(dictionary: "majestic_animations_12", name: "square_up", flag: 1, looped: true, price: 3500, music: "square_up")},
                { "animations.list.WithoutYou", new AnimationData(dictionary: "majestic_animations_12", name: "without_you", flag: 1, looped: true, price: 3500, music: "without_you")},
                { "animations.list.RunItDown", new AnimationData(dictionary: "majestic_animations_12", name: "run_it_down", flag: 1, looped: true, price: 3500, music: "run_it_down")},
                { "animations.list.Goated", new AnimationData(dictionary: "majestic_animations_12", name: "goated", flag: 1, looped: true, price: 3500, music: "goated")},
                { "animations.list.CelebrateMe", new AnimationData(dictionary: "majestic_animations_12", name: "celebrate_me", flag: 1, looped: true, price: 3500, music: "celebrate_me")},
                { "animations.list.PayItOff", new AnimationData(dictionary: "majestic_animations_12", name: "pay_it_off", flag: 1, looped: true, price: 3500, music: "pay_it_off")},
                { "animations.list.FastFlex", new AnimationData(dictionary: "majestic_animations_12", name: "fast_flex", flag: 1, looped: true, price: 3500, music: "fast_flex")},
                { "animations.list.GetOutOfYourMind", new AnimationData(dictionary: "majestic_animations_12", name: "get_out_of_your_mind", flag: 1, looped: true, price: 3500, music: "get_out_of_your_mind")},
                { "animations.list.LitDance", new AnimationData(dictionary: "majestic_animations_dances_1", name: "lit_dance", flag: 1, looped: true, price: 3500, music: "lit_dance", vipStatus: 10)},
                { "animations.list.TakeTheElf", new AnimationData(dictionary: "majestic_animations_props_7", name: "take_the_elf", flag: 1, looped: true, price: 3500, music: "take_the_elf", battlepass: true, propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_nw_bell", dictionary: "", name: "", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.SnowDay", new AnimationData(dictionary: "majestic_animations_props_7", name: "snowman_player", flag: 1, looped: false, price: 3500, music: "snowman", battlepass: true, propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_snowman_prop", dictionary: "majestic_animations_props_7", name: "snowman_prop", bone: 56604, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.ChoiceKnit", new AnimationData(dictionary: "majestic_animations_props_6", name: "choice_knit_player", flag: 1, looped: false, price: 3500, music: "choice_knit", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_choice_knit", dictionary: "majestic_animations_props_6", name: "choice_knit_prop", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.ShaolinSip", new AnimationData(dictionary: "majestic_animations_props_6", name: "shaolin_sip", flag: 1, looped: true, price: 3500, battlepass: true, music: "shaolin_sip", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_shaolin_sip", dictionary: "", name: "", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.LilTreat", new AnimationData(dictionary: "majestic_animations_props_6", name: "treat_player", flag: 33, looped: true, price: 3500, music: "treat", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_treat", dictionary: "majestic_animations_props_6", name: "treat_prop", bone: 35502, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.Sparkler", new AnimationData(dictionary: "majestic_animations_props_6", name: "sparkler", flag: 49, looped: true, price: 3500, music: "sparkler", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_sparkler", dictionary: "majestic_animations_props_6", name: "sparkler_prop", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.TelekenetikCookies", new AnimationData(dictionary: "majestic_animations_props_6", name: "telekinetic_player", flag: 1, looped: false, price: 3500, music: "telekinetic", propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_telekinetic", dictionary: "majestic_animations_props_6", name: "telekinetic_prop", bone: 36029, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                },
                { "animations.list.TangerineJuggling", new AnimationData(dictionary: "majestic_animations_props_6", name: "tangerine_player", flag: 49, looped: true, price: 3500, music: "tangerine", battlepass: true, propsData: new List<AnimationPropsData>()
                    {
                        new AnimationPropsData(model: "mj_tangerine", dictionary: "majestic_animations_props_6", name: "tangerine_prop", bone: 6286, new Vector3(0, 0, 0), new Vector3(0, 0, 0)),
                    })
                }
            })
        };
    }
}
