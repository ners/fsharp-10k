namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9642 = Foo of Foo9641 | Bar

[<RequireQualifiedAccess>]
module Foo9642 =
    let foo: Foo9642 = Foo9642.Foo Foo9641.foo
