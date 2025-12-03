namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5395 = Foo of Foo5394 | Bar

[<RequireQualifiedAccess>]
module Foo5395 =
    let foo: Foo5395 = Foo5395.Foo Foo5394.foo
