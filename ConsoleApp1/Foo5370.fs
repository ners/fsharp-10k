namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5370 = Foo of Foo5369 | Bar

[<RequireQualifiedAccess>]
module Foo5370 =
    let foo: Foo5370 = Foo5370.Foo Foo5369.foo
