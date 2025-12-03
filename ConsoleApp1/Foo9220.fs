namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9220 = Foo of Foo9219 | Bar

[<RequireQualifiedAccess>]
module Foo9220 =
    let foo: Foo9220 = Foo9220.Foo Foo9219.foo
