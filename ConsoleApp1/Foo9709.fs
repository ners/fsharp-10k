namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9709 = Foo of Foo9708 | Bar

[<RequireQualifiedAccess>]
module Foo9709 =
    let foo: Foo9709 = Foo9709.Foo Foo9708.foo
