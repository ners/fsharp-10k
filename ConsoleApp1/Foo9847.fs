namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9847 = Foo of Foo9846 | Bar

[<RequireQualifiedAccess>]
module Foo9847 =
    let foo: Foo9847 = Foo9847.Foo Foo9846.foo
