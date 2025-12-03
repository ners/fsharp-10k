namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9556 = Foo of Foo9555 | Bar

[<RequireQualifiedAccess>]
module Foo9556 =
    let foo: Foo9556 = Foo9556.Foo Foo9555.foo
