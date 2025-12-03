namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2709 = Foo of Foo2708 | Bar

[<RequireQualifiedAccess>]
module Foo2709 =
    let foo: Foo2709 = Foo2709.Foo Foo2708.foo
