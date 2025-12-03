namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9803 = Foo of Foo9802 | Bar

[<RequireQualifiedAccess>]
module Foo9803 =
    let foo: Foo9803 = Foo9803.Foo Foo9802.foo
