namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1418 = Foo of Foo1417 | Bar

[<RequireQualifiedAccess>]
module Foo1418 =
    let foo: Foo1418 = Foo1418.Foo Foo1417.foo
