namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5519 = Foo of Foo5518 | Bar

[<RequireQualifiedAccess>]
module Foo5519 =
    let foo: Foo5519 = Foo5519.Foo Foo5518.foo
