namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo600 = Foo of Foo599 | Bar

[<RequireQualifiedAccess>]
module Foo600 =
    let foo: Foo600 = Foo600.Foo Foo599.foo
