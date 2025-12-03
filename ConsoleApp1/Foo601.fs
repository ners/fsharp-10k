namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo601 = Foo of Foo600 | Bar

[<RequireQualifiedAccess>]
module Foo601 =
    let foo: Foo601 = Foo601.Foo Foo600.foo
