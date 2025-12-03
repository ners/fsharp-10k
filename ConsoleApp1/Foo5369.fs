namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5369 = Foo of Foo5368 | Bar

[<RequireQualifiedAccess>]
module Foo5369 =
    let foo: Foo5369 = Foo5369.Foo Foo5368.foo
