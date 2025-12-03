namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5295 = Foo of Foo5294 | Bar

[<RequireQualifiedAccess>]
module Foo5295 =
    let foo: Foo5295 = Foo5295.Foo Foo5294.foo
