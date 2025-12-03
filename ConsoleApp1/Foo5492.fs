namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5492 = Foo of Foo5491 | Bar

[<RequireQualifiedAccess>]
module Foo5492 =
    let foo: Foo5492 = Foo5492.Foo Foo5491.foo
