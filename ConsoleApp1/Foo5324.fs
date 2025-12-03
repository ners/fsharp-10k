namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5324 = Foo of Foo5323 | Bar

[<RequireQualifiedAccess>]
module Foo5324 =
    let foo: Foo5324 = Foo5324.Foo Foo5323.foo
