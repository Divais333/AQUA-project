<script>
	import './main.sass'
	export let popupData

	const statuses = [
		{
			code: 'kick',
			status: 'Вас кикнули',
			text: 'Вас кикнул Администратор : Dmitriy Jaguar вы можете обжаловать кик на форуме проекта https://forum.redage.net/',
			button: 'Обжаловать'
		},
		{
			code: 'ban',
			status: 'Вы забанены',
			text: 'Вас забанил Администратор : Dmitrio Jaguarchik до 21.22.2019 причина: Вылил ягуар https://forum.redage.net/',
			button: 'Обжаловать'
		},
		{
			code: 'restart',
			status: 'Сервер на рестарте',
			text: 'В данный момент сервер на рестарте, ожадайте в течении 5 минут сервер запустится',
			button: 'Встать в очередь'
		}
	]

	const GTA_COLOR_TAGS = /~[0-9a-z_#=]+~/gi
	const GTA_NEWLINE_TAG = /~n~/gi

    const stripGtaFormatting = (value) => {
	if (!value || typeof value !== 'string') return ''

	return value
	    .replace(GTA_NEWLINE_TAG, '\n')
	    .replace(GTA_COLOR_TAGS, '')
	    .replace(/\r\n/g, '\n')
	    .replace(/\r/g, '')
	    .trim()
    }

	const escapeHtml = (value = '') => value
		.replace(/&/g, '&amp;')
		.replace(/</g, '&lt;')
		.replace(/>/g, '&gt;')
		.replace(/"/g, '&quot;')
		.replace(/'/g, '&#39;')

	let currentStatus = 0

	$: popupType = popupData?.Type ?? ''
	$: sanitizedTitle = stripGtaFormatting(popupData?.Title)
	$: sanitizedTextRaw = stripGtaFormatting(popupData?.Text)
	$: sanitizedTextHtml = escapeHtml(sanitizedTextRaw).replace(/\n/g, '<br>')
</script>

<div id="mainpopup" class={popupType}>
	<div class="mainpopup__back hud__icon-warning"></div>
	<div class="mainpopup__main {popupType}">
		<div class="mainpopup__smallback hud__icon-warning"></div>
		<div class="popup__title {popupType}">{sanitizedTitle}</div>
		<div class="popup__subtitle">
			{@html sanitizedTextHtml}
		</div>
		{#if false}
			<div class="box-between">
				<div class="popup__button big {popupType}">
					{statuses[currentStatus].button}
				</div>
				<div class="popup__button red">{'Назад'}</div>
			</div>
		{/if}
	</div>
</div>
