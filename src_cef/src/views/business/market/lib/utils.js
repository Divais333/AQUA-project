export function formatNumberWithCommas(number) {
  return number.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
}

export function getEndLetters(word, count) {
  const lastDigit = count % 10;
  const lastTwoDigits = count % 100;

  if (word === 'товар') {
    if (lastDigit === 1 && lastTwoDigits !== 11) return 'товар';
    if ([2, 3, 4].includes(lastDigit) && ![12, 13, 14].includes(lastTwoDigits)) return 'товари';
    return 'товаров';
  }

  if (word === 'предмет') {
    if (lastDigit === 1 && lastTwoDigits !== 11) return 'предмет';
    if ([2, 3, 4].includes(lastDigit) && ![12, 13, 14].includes(lastTwoDigits)) return 'предмети';
    return 'предметов';
  }

  return word;
}