// Che generic C# (Value<string>, List<Dictionary<string, int>>) trước khi xử lý Razor.
// razorfmt và linter đều có thể đọc nhầm các dấu <> này thành thẻ HTML.

const OPEN = "";
const CLOSE = "";

// Đối số kiểu phải là từ khóa kiểu C# hoặc tên viết hoa; thẻ HTML trong dự án viết thường.
const TYPE_START =
  /^<\s*\(?\s*(?:(?:bool|byte|sbyte|char|decimal|double|float|int|uint|nint|nuint|long|ulong|short|ushort|object|string|dynamic)\b|\p{Lu})/u;
const TYPE_CHARACTER = /[\p{L}\p{N}_\s.,?[\]():]/u;

function findGenericEnd(line, start) {
  let depth = 0;
  for (let index = start; index < line.length; index += 1) {
    const character = line[index];
    if (character === "<") depth += 1;
    else if (character === ">") {
      depth -= 1;
      if (depth === 0) return index;
    } else if (!TYPE_CHARACTER.test(character)) return -1;
  }
  return -1;
}

function maskLine(line) {
  let result = "";
  let copied = 0;
  for (let index = 1; index < line.length; index += 1) {
    if (line[index] !== "<" || !/[\p{L}\p{N}_]/u.test(line[index - 1])) continue;
    if (!TYPE_START.test(line.slice(index))) continue;
    const end = findGenericEnd(line, index);
    if (end < 0) continue;
    const generic = line
      .slice(index, end + 1)
      .replaceAll("<", OPEN)
      .replaceAll(">", CLOSE);
    result += line.slice(copied, index) + generic;
    copied = end + 1;
    index = end;
  }
  return result + line.slice(copied);
}

export function maskGenerics(source) {
  if (source.includes(OPEN) || source.includes(CLOSE)) {
    throw new Error("Razor source contains reserved private-use characters U+E000/U+E001.");
  }
  return source.split("\n").map(maskLine).join("\n");
}

export function unmaskGenerics(source) {
  return source.replaceAll(OPEN, "<").replaceAll(CLOSE, ">");
}
