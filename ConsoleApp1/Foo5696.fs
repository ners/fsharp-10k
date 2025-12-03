namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5696 = Foo of Foo5695 | Bar

[<RequireQualifiedAccess>]
module Foo5696 =
    let foo: Foo5696 = Foo5696.Foo Foo5695.foo
