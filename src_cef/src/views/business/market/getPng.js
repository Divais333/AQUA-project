export const configImages = [
    { name: 'Сим-карта', url: 'inventoryItems/items/sm-icon-sim.png' },
    { name: 'Рабочий топор', url: 'inventoryItems/items/244.png' },
    { name: 'Обычная кирка', url: 'inventoryItems/items/234.png' },
    { name: 'Усиленная кирка', url: 'inventoryItems/items/235.png' },
    { name: 'Профессиональная кирка', url: 'inventoryItems/items/236.png' },
    { name: 'Сумка', url: 'inventoryItems/clothes/male/bags/40_0.png' },
    { name: 'Сумка с дрелью', url: 'inventoryItems/items/15.png' },
    { name: 'Стяжки', url: 'inventoryItems/items/18.png' },
    { name: 'Мешок', url: 'inventoryItems/items/17.png' },
    { name: 'Бронежилет', url: 'inventoryItems/items/-9.png' },
    { name: 'Отмычка для замков', url: 'inventoryItems/items/11.png' },
    { name: 'Военная отмычка', url: 'inventoryItems/items/16-war.png' },
    { name: 'Радиоперехватчик', url: 'inventoryItems/items/279.png' },
    { name: 'QR-код', url: 'inventoryItems/items/270.png' },
    { name: 'Услуга по отмыву денег', url: 'inventoryItems/items/otmyv.png' },
    { name: 'Понизить розыск', url: 'inventoryItems/items/rozysk.png' },
    { name: 'Взломать наручники', url: 'inventoryItems/items/naruchniki.png' },
    { name: 'Мед. карта', url: 'inventoryItems/items/med.png' },
    { name: 'Лотерейный билет', url: 'inventoryItems/items/lottery.png' },
    { name: 'Лицензия на оружие', url: 'inventoryItems/items/litsenzia.png' },
    { name: 'Угон автотранспорта', url: 'inventoryItems/items/ugon.png' },
    { name: 'Перевозка автотранспорта', url: 'inventoryItems/items/perevozkaa.png' },
    { name: 'Перевозка оружия', url: 'inventoryItems/items/perevozkaw.png' },
    { name: 'Перевозка денег', url: 'inventoryItems/items/perevozkam.png' },
    { name: 'Перевозка трупов', url: 'inventoryItems/items/perevozkat.png' },
    { name: 'Сдать бронежилет', url: 'inventoryItems/items/-9.png' }
  ];
  
  export function getPng(item, iconInfo) {
      try {
          if (!item) return '';
  
          // Проверяем есть ли предмет в configImages
          const configImage = configImages.find(img => 
              img.name === item.name || 
              img.name === item.Name || 
              (iconInfo && img.name === iconInfo.Name)
          );
          
          if (configImage) {
              return `${document.cloud}/${configImage.url}`;
          }
  
          // Для одежды используем специальную логику
          if (item.ItemId !== ItemId.BodyArmor && iconInfo?.functionType === ItemType.Clothes) {
              let pngDirectory = "inventoryItems/clothes";
              
              let dataParse;
              if (item.Data && item.Data.split("_").length) {
                  dataParse = item.Data.split("_");
              }
      
              let drawableId = 0;
              let textureId = 0;
  
              if (dataParse && dataParse[0] != undefined)
                  drawableId = Number(dataParse[0]);
  
              if (dataParse && dataParse[1] != undefined)
                  textureId = Number(dataParse[1]);
  
              if (dataParse && Bool(dataParse[2])) 
                  pngDirectory += "/male"
              else 
                  pngDirectory += "/female"
              
              switch (item.ItemId) {
                  case ItemId.Mask:
                      pngDirectory += "/masks"
                      break;
                  case ItemId.Glasses:
                      pngDirectory += "/glasses"
                      break;                 
                  case ItemId.Ears:
                      pngDirectory += "/ears"
                      break;
                  case ItemId.Jewelry:
                      pngDirectory += "/accessories"
                      break;                   
                  case ItemId.Bracelets:
                      pngDirectory += "/bracelets"
                      break;
                  case ItemId.Hat:
                      pngDirectory += "/hats"
                      break;
                  case ItemId.Leg:
                      pngDirectory += "/legs"
                      break;
                  case ItemId.Feet:
                      pngDirectory += "/shoes"
                      break;  
                  case ItemId.Top:
                      pngDirectory += "/tops"
                      break;
                  case ItemId.Undershit:
                      pngDirectory += "/undershit"
                      break;
                  case ItemId.Watches:
                      pngDirectory += "/watches"
                      break;                    
                  case ItemId.Bag:
                      pngDirectory += "/bags"
                      break;
                  case ItemId.Gloves:
                      pngDirectory += "/gloves"
                      break;
              }
              pngDirectory += `/${drawableId}_${textureId}`
              return `${document.cloud}/${pngDirectory}.png`;
          } 
          
          // Для купонов на машины
          if (item.ItemId === ItemId.CarCoupon && item.Data) {
              return `${document.cloud}/inventoryItems/vehicle/${item.Data.toLowerCase()}.png`;
          }
  
          // Стандартный путь для остальных предметов
          const id = Math.abs(item.ItemId || item.itemId);
          return `${document.cloud}/inventoryItems/items/${id}.png`;
      }
      catch (e) {
          console.error("getPng error:", e);
          return '';
      }
  }
  
  const Bool = (text) => {
      return String(text).toLowerCase() === "true";
  }
  
  export const isPng = (url) => {
      return /^((ftp|http|https):\/\/)?(www\.)?([A-Za-zА-Яа-я0-9]{1}[A-Za-zА-Яа-я0-9\-]*\.?)*\.{1}[A-Za-zА-Яа-я0-9-]{2,8}(\/([\w#!:.?+=&%@!\-\/])*)?/.test(url);
  }