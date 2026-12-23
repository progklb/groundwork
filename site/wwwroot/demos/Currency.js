import { bar, button, make, message } from '../ui.js';

const COINS = [['gold', '#ffd23f'], ['wood', '#d9a066'], ['amber', '#ffa94d']];

export default (place, stall) => {
  stall.Start();
  const names = stall.Names(), prices = stall.Prices(), text = message('Prices can mix currencies. You pay all of it, or nothing at all.');
  const purse = make('div', { className: 'purse' }), list = make('ul', { className: 'stall' });
  const act = action => () => { text.textContent = action(); show(); };

  const have = names.map((name, i) => {
    const price = COINS.map(([coin], c) => [prices[i * COINS.length + c], coin]).filter(([amount]) => amount).map(([amount, coin]) => `${amount} ${coin}`).join(', ');
    const count = make('small'), sell = button('Sell', act(() => stall.Sell(i))), buy = button('Buy', act(() => stall.Buy(i)));
    buy.ariaLabel = `Buy: ${name}`;
    sell.ariaLabel = `Sell: ${name}`;
    list.append(make('li', {}, make('div', {}, make('b', { textContent: name }), count), buy, sell));
    return owned => { count.textContent = price + (owned ? `. You have ${owned}` : ''); sell.disabled = !owned; };
  });
  function show() {
    purse.replaceChildren(...Array.from(stall.Held(), (amount, i) => {
      const coin = make('span', { textContent: `${amount} ${COINS[i][0]}` });
      coin.style.background = COINS[i][1];
      return coin;
    }));
    stall.Have().forEach((owned, i) => have[i](owned));
  }

  place.append(purse);
  bar(place, text, button('Dig for more', act(() => stall.Dig())));
  place.append(list);
  show();
};
