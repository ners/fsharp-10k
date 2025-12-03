namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo841 = Foo of Foo840 | Bar

[<RequireQualifiedAccess>]
module Foo841 =
    let foo: Foo841 = Foo841.Foo Foo840.foo
