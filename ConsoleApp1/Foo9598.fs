namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9598 = Foo of Foo9597 | Bar

[<RequireQualifiedAccess>]
module Foo9598 =
    let foo: Foo9598 = Foo9598.Foo Foo9597.foo
