<script>
	import './style.sass'

  import { createEventDispatcher } from 'svelte';
  const dispatch = createEventDispatcher();

  function handleOpenCrush() {
    dispatch('openCrush');
  }

	//import image
	import iconDiamond from '../../assets/svg/iconDiamond.svg'
	import iconPlay from '../../assets/svg/iconPlay.svg'
	import iconStar from '../../assets/svg/iconStar.svg'
	import bgCell from '../../assets/svg/bgCell.svg'
	import imgReward from '../../assets/img/imgReward.png'
	import imgRef from '../../assets/img/imgRef.png'
	import imgLuckySprint from '../../assets/img/imgLuckySprint.png'
	import imgCrush from '../../assets/img/imgCrush.png'
	import imgMines from '../../assets/img/imgMines.png'
	import imgPocker from '../../assets/img/imgPocker.png'
	import imgRulette from '../../assets/img/imgRulette.png'
	import imgDice from '../../assets/img/imgDice.png'
	import imgTitle from '../../assets/img/imgTitle.png'
	import imgAchievement from '../../assets/img/imgAchievement.png'
	import iconNotify from '../../assets/svg/iconNotify.svg'
	import iconPlus from '../../assets/svg/iconPlus.svg'
  import topPocker from '../../assets/img/topPocker.png'
  import atPic from '../../assets/img/atPic.png'
  import sPic from '../../assets/img/sPic.png'
  import fPic from '../../assets/img/fPic.png'
	import personSec from '../../assets/img/personSec.png'
	import personFir from '../../assets/img/personFir.png'

	let images = {
		iconDiamond: iconDiamond,
		iconPlay: iconPlay,
		iconStar: iconStar,
		bgCell: bgCell,
		imgReward: imgReward,
		imgRef: imgRef,
		imgLuckySprint: imgLuckySprint,
		imgCrush: imgCrush,
		imgMines: imgMines,
		imgPocker: imgPocker,
		imgRulette: imgRulette,
		imgDice: imgDice,
		imgTitle: imgTitle,
		imgAchievement: imgAchievement,
		iconNotify: iconNotify,
		iconPlus: iconPlus,
    topPocker: topPocker,
    atPic: atPic,
    sPic: sPic,
    fPic: fPic,
    personSec: personSec,
    personFir: personFir
	}

	const getImageSrc = (imageName) => images[imageName] || ''

  // game types
  const gameTypes = {
    0: { name: 'Pocker', image: 'topPocker' },
    1: { name: 'Crush', image: 'topPocker' },
    2: { name: 'Mines', image: 'topPocker' },
    3: { name: 'Rulette', image: 'topPocker' },
    4: { name: 'Dice', image: 'topPocker' },
  };

  function formatNumber(num) {
    const [whole, decimal] = num.toString().split('.');
    return {
      whole: whole.replace(/\B(?=(\d{3})+(?!\d))/g, "."),
      decimal: decimal || '00'
    };
  }

	// user data
	let userInfo = {
		name: 'Ezeqel Benzii',
    userAvatar: 'https://i.imgur.com/Bm1aXnq.jpeg',
		balance: '999999.99'
	}

	window.updateUserInfo = function (_name, _balance) {
		userInfo.name = _name
		userInfo.balance = _balance
	}

	// user rating data
	let ratings = [
		{
			id: 1,
      userPic: 'https://i.imgur.com/Bm1aXnq.jpeg',
			name: 'Ezeqel Benzii',
			static: '35400',
			win: '999999.99',
			isOnline: true
		},
		{
			id: 2,
      userPic: 'https://i.imgur.com/Bm1aXnq.jpeg',
			name: 'Stas Benzii',
			static: '35400',
			win: '999999.99',
			isOnline: false
		}
	]

  window.updateRating = function (rating) {
    if (Array.isArray(rating)) {
        rating.forEach(r => {
            const existingRatingIndex = ratings.findIndex((rItem) => rItem.id === r.id);
            
            if (existingRatingIndex !== -1) {
                ratings[existingRatingIndex] = { ...ratings[existingRatingIndex], ...r };
            } else {
                ratings.push(r);
            }
        });
    } else {
        const existingRatingIndex = ratings.findIndex((rItem) => rItem.id === rating.id);
        
        if (existingRatingIndex !== -1) {
            ratings[existingRatingIndex] = { ...ratings[existingRatingIndex], ...rating };
        } else {
            ratings.push(rating);
        }
    }
	};

  // achievement data
	let achievements = [
		{
			id: 1,
			title: 'Всё или ничего',
			text: 'Поставьте все свои деньги с баланса.',
		},
		{
			id: 2,
			title: 'Всё или ничего',
			text: 'Поставьте все свои деньги с баланса.',
		}
	]

  window.updateAchievement = function (achievement) {
    if (Array.isArray(achievement)) {
        achievement.forEach(a => {
            const existingAchievementIndex = achievements.findIndex((aItem) => aItem.id === a.id);
            
            if (existingAchievementIndex !== -1) {
                achievements[existingAchievementIndex] = { ...achievements[existingAchievementIndex], ...a };
            } else {
                achievements.push(a);
            }
        });
    } else {
        const existingAchievementIndex = achievements.findIndex((aItem) => aItem.id === achievement.id);
        
        if (existingAchievementIndex !== -1) {
            achievements[existingAchievementIndex] = { ...achievements[existingAchievementIndex], ...achievement };
        } else {
            achievements.push(achievement);
        }
    }
};

    // top data
	let tops = [
		{
			id: 1,
			game: 0,
			username: 'Ezeqel Benzii',
      userImage: 'https://i.imgur.com/Bm1aXnq.jpeg',
			time: '12:00',
			bet: 999999.99,
			cash: 999999.99,
		},
		{
			id: 2,
			game: 1,
			username: 'Stas Benzii',
      userImage: 'https://i.imgur.com/Bm1aXnq.jpeg',
			time: '12:00',
			bet: 999999.99,
			cash: 999999.99,
		}
	]

  window.updateTop = function (top) {
    if (Array.isArray(top)) {
        top.forEach(t => {
            const existingTopIndex = tops.findIndex((tItem) => tItem.id === t.id);
            
            if (existingTopIndex !== -1) {
                tops[existingTopIndex] = { ...tops[existingTopIndex], ...t };
            } else {
                tops.push(t);
            }
        });
    } else {
        const existingTopIndex = tops.findIndex((tItem) => tItem.id === top.id);
        
        if (existingTopIndex !== -1) {
            tops[existingTopIndex] = { ...tops[existingTopIndex], ...top };
        } else {
            tops.push(top);
        }
    }
};
</script>

<div class="Menu">
	<div class="wrapperMenu">
		<div class="leftBlock">
			<div class="headBlock">
				<div class="titleHead">
					<div class="titleImage">
						<img id="main" src={getImageSrc('iconDiamond')} alt="" />
						<img id="blur" src={getImageSrc('iconDiamond')} alt="" />
					</div>
					<div class="titleText">
						<span id="yellow">BEST</span>
						<span>CASINO</span>
					</div>
				</div>
				<div class="imageHead">
					<img id="main" src={getImageSrc('imgTitle')} alt="" />
					<img id="blur" src={getImageSrc('imgTitle')} alt="" />
				</div>
			</div>
			<div class="ratingBlock">
				<div class="onlineBlock">
					<span>ONLINE</span>
					<div class="onlineValueBlock">
						<span id="text">Active:</span>
						<div class="onlineMark">
							<div class="onlideInsideMark"></div>
						</div>
						<span id="value">530</span>
					</div>
					<img src={getImageSrc('personFir')} alt="" />
				</div>
				<div class="ratingList">
					<div class="ratingTitle">
						<div class="ratingStar">
							<img id="main" src={getImageSrc('iconStar')} alt="" />
							<img id="blur" src={getImageSrc('iconStar')} alt="" />
						</div>
						<span>Топ игроков</span>
						<img id="main" src={getImageSrc('personSec')} alt="" />
						<img id="blur" src={getImageSrc('personSec')} alt="" />
					</div>
					<div class="ratingRoster">
						{#each ratings as rat}
							<div class="rathingCell">
								<div class="profileCell">
									<div class="avatarCell">
                    <img src={rat.userPic} alt="">
                  </div>
									<div class="onlineCell" class:isOnline={rat.isOnline}></div>
								</div>
								<div class="infoCell">
									<span>{rat.name}</span>
									<div class="infoBlock">
										<span>Static ID: <span id="white">#{rat.static}</span></span>
										<span>Выигрыш: <span id="green">$</span> <span id="white">{formatNumber(rat.win).whole}</span>.{formatNumber(rat.win).decimal}</span>
									</div>
								</div>
							</div>
						{/each}
					</div>
				</div>
			</div>
		</div>
		<div class="midBlock">
			<div class="bonusBlock">
				<div class="rewardBlock">
					<img src={getImageSrc('bgCell')} alt="" />
					<div class="wrapperBlock">
						<div class="infoBlock">
							<span id="title">Получайте<br />награды<br />за игру</span>
							<span id="text">Чем больше вы<br />играете, тем больше<br />зарабатываете!</span>
						</div>
						<img src={getImageSrc('imgReward')} alt="" />
					</div>
				</div>
				<div class="refBlock">
					<img src={getImageSrc('bgCell')} alt="" />
					<div class="wrapperBlock">
						<div class="infoBlock">
							<span id="title">реферальная<br />система</span>
							<span id="text">Зарабатывайте<br />дополнительные бонусы,<br />приглашая друзей!</span>
						</div>
						<img src={getImageSrc('imgRef')} alt="" />
					</div>
				</div>
				<div class="luckySprintBlock">
					<img src={getImageSrc('bgCell')} alt="" />
					<div class="wrapperBlock">
						<div class="infoBlock">
							<span id="title">lucky<br />sprint</span>
							<span id="text">Испытайте удачу,<br />прокрутив колесо<br />фортуны!</span>
						</div>
						<img src={getImageSrc('imgLuckySprint')} alt="" />
					</div>
				</div>
			</div>
			<div class="gameBlock">
				<div class="gridGame">
					<div class="cellGame" id="crush">
						<img src={getImageSrc('bgCell')} alt="" />
						<div class="wrapperGame">
							<div class="infoGame">
								<span id="title">CRUSH</span>
								<span id="subtitle">CRUSH</span>
								<div class="playButton" on:click={handleOpenCrush}>
									<img src={getImageSrc('iconPlay')} alt="" />
								</div>
							</div>
							<img src={getImageSrc('imgCrush')} alt="" />
						</div>
					</div>
					<div class="cellGame" id="mines">
						<img src={getImageSrc('bgCell')} alt="" />
						<div class="wrapperGame">
							<div class="infoGame">
								<span id="title">MINES</span>
								<span id="subtitle">MINES</span>
								<div class="playButton">
									<img src={getImageSrc('iconPlay')} alt="" />
								</div>
							</div>
							<img src={getImageSrc('imgMines')} alt="" />
						</div>
					</div>
					<div class="cellGame" id="pocker">
						<img src={getImageSrc('bgCell')} alt="" />
						<div class="wrapperGame">
							<div class="infoGame">
								<span id="title">POCKER</span>
								<span id="subtitle">POCKER</span>
								<div class="playButton">
									<img src={getImageSrc('iconPlay')} alt="" />
								</div>
							</div>
							<img src={getImageSrc('imgPocker')} alt="" />
						</div>
					</div>
					<div class="cellGame" id="rulette">
						<img src={getImageSrc('bgCell')} alt="" />
						<div class="wrapperGame">
							<div class="infoGame">
								<span id="title">RULETTE</span>
								<span id="subtitle">RULETTE</span>
								<div class="playButton">
									<img src={getImageSrc('iconPlay')} alt="" />
								</div>
							</div>
							<img src={getImageSrc('imgRulette')} alt="" />
						</div>
					</div>
				</div>
				<div class="cellGame" id="rulette">
					<img src={getImageSrc('bgCell')} alt="" />
					<div class="wrapperGame">
						<div class="infoGame">
							<span id="title">dice</span>
							<span id="subtitle">dice</span>
							<div class="playButton">
								<img src={getImageSrc('iconPlay')} alt="" />
							</div>
						</div>
						<img src={getImageSrc('imgDice')} alt="" />
					</div>
				</div>
			</div>
			<div class="betBlock">
				<div class="betTitles">
					<div class="betGame">
						<span>Игра</span>
					</div>
					<div class="betUser">
						<span>Пользователь</span>
					</div>
					<div class="betTime">
						<span>Время</span>
					</div>
					<div class="betValue">
						<span>Ставка</span>
					</div>
					<div class="betCash">
						<span>Вывод</span>
					</div>
				</div>
				<div class="betList">
          {#each tops as item}
          <div class="betCell">
            <div class="betGame">
              <div class="betGameBlock">
                <img src={getImageSrc(gameTypes[item.game].image)} alt={gameTypes[item.game].name} />
                <div class="rect"></div>
              </div>
              <span>{gameTypes[item.game].name}</span>
            </div>
            <div class="betUser">
              <img src={item.userImage} alt={item.username}>
              <span>{item.username}</span>
            </div>
            <div class="betTime">
              <span>{item.time}</span>
            </div>
            <div class="betValue">
              <span>$ {formatNumber(item.bet).whole}</span>
              <span id="darkGray">.{formatNumber(item.bet).decimal}</span>
            </div>
            <div class="betCash">
              <span>$ {formatNumber(item.cash).whole}</span>
              <span id="darkGreen">.{formatNumber(item.cash).decimal}</span>
            </div>
          </div>
        {/each}
				</div>
			</div>
		</div>
		<div class="rightBlock">
			<div class="headBlock">
				<div class="titleHead">
					<div class="avatarCell">
            <img src={userInfo.userAvatar} alt="">
          </div>
					<div class="infoCell">
						<span>{userInfo.name}</span>
						<div class="infoBlock">
							<span>Выигрыш: <span id="green">$</span> <span id="white">{formatNumber(userInfo.balance).whole}</span>.{formatNumber(userInfo.balance).decimal}</span>
						</div>
					</div>
				</div>
				<div class="buttonsHead">
					<div class="buttonHead">
						<div class="buttonWrapper">
							<img id="blur" src={getImageSrc('iconNotify')} alt="" />
						</div>
					</div>
					<div class="buttonHead">
						<div class="buttonWrapper">
							<img id="blur" src={getImageSrc('iconPlus')} alt="" />
						</div>
					</div>
				</div>
			</div>
			<div class="rosterBlock">
				<div class="rosterTitle">
					<div class="ratingStar">
						<img id="main" src={getImageSrc('iconStar')} alt="" />
						<img id="blur" src={getImageSrc('iconStar')} alt="" />
					</div>
					<span>Достижения</span>
          <div class="achievementImage">
						<img id="main" src={getImageSrc('atPic')} alt="" />
						<img id="blur" src={getImageSrc('atPic')} alt="" />
					</div>
				</div>
				<div class="ratingRoster">
          {#each achievements as item}
          <div class="rathingCell">
            <div class="imgCell">
              <img src={getImageSrc('imgAchievement')} alt={item.title} />
            </div>
            <div class="infoCell">
              <span id="title">{item.title}</span>
              <span id="text">{item.text}</span>
            </div>
          </div>
        {/each}
				</div>
			</div>
		</div>
	</div>
</div>
