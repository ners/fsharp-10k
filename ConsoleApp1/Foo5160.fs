namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5160 = Foo of Foo5159 | Bar

[<RequireQualifiedAccess>]
module Foo5160 =
    let foo: Foo5160 = Foo5160.Foo Foo5159.foo
