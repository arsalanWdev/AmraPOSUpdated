import sys

folder = sys.argv[1]

def keep(path, test):
    with open(path, "r", encoding="utf-8-sig") as handle:
        lines = [line for line in handle.read().splitlines() if line.strip() != ""]
    with open(path, "w", encoding="utf-8") as handle:
        for line in lines:
            if test(line):
                handle.write(line + "\n")

keep(folder + "/sales.csv", lambda line: int(line.split(",")[0]) <= 4)
keep(folder + "/saleitems.csv", lambda line: int(line.split(",")[0]) <= 4)
keep(folder + "/returns.csv", lambda line: int(line.split(",")[0]) <= 1)
keep(folder + "/products.csv", lambda line: line.split(",")[0] != "8")

path = folder + "/products.csv"
with open(path, "r", encoding="utf-8") as handle:
    lines = handle.read().splitlines()
out = []
for line in lines:
    parts = line.split(",")
    if parts[0] == "4":
        parts[4] = "18"
    out.append(",".join(parts))
with open(path, "w", encoding="utf-8") as handle:
    handle.write("\n".join(out) + "\n")

print("trimmed", folder)
