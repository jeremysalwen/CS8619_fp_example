#nullable enable

byte? b = 1;
b -= 1; // CS8619: Nullability of reference types in value of type 'byte?' doesn't match target type 'byte?'
