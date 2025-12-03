namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5323 = Foo of Foo5322 | Bar

[<RequireQualifiedAccess>]
module Foo5323 =
    let foo: Foo5323 = Foo5323.Foo Foo5322.foo
