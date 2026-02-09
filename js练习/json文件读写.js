const fs = require('fs').promises;

async function readJsonFile() {
  try {
    const data = await fs.readFile('d:\\CSharpNotes\\js\\tt.json', 'utf8');
    const jsonData = JSON.parse(data);
    console.log(jsonData);
    return jsonData;
  } catch (error) {
    console.error('读取失败:', error);
  }
}

async function writeJsonFile() {
  try {
    const data = await fs.readFile('d:\\CSharpNotes\\js\\tt.json', 'utf8');
    const jsonData = JSON.parse(data);
    jsonData.age = 18;
    jsonData.name = "Bob"
    await fs.writeFile('d:\\CSharpNotes\\js\\tt.json', JSON.stringify(jsonData, null, 2), 'utf8');
    console.log('JSON文件已更新');
    console.log('新数据:', jsonData);
  } catch (error) {
    console.error('写入失败:', error);
  }
}
readJsonFile()
  .then(() => writeJsonFile());