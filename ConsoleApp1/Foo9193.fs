namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9193 = Foo of Foo9192 | Bar

[<RequireQualifiedAccess>]
module Foo9193 =
    let foo: Foo9193 = Foo9193.Foo Foo9192.foo
