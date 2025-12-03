namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5701 = Foo of Foo5700 | Bar

[<RequireQualifiedAccess>]
module Foo5701 =
    let foo: Foo5701 = Foo5701.Foo Foo5700.foo
