namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5643 = Foo of Foo5642 | Bar

[<RequireQualifiedAccess>]
module Foo5643 =
    let foo: Foo5643 = Foo5643.Foo Foo5642.foo
