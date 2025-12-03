namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5318 = Foo of Foo5317 | Bar

[<RequireQualifiedAccess>]
module Foo5318 =
    let foo: Foo5318 = Foo5318.Foo Foo5317.foo
