namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5697 = Foo of Foo5696 | Bar

[<RequireQualifiedAccess>]
module Foo5697 =
    let foo: Foo5697 = Foo5697.Foo Foo5696.foo
