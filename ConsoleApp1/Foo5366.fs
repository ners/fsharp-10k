namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5366 = Foo of Foo5365 | Bar

[<RequireQualifiedAccess>]
module Foo5366 =
    let foo: Foo5366 = Foo5366.Foo Foo5365.foo
