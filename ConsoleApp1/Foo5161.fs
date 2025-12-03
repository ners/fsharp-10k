namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5161 = Foo of Foo5160 | Bar

[<RequireQualifiedAccess>]
module Foo5161 =
    let foo: Foo5161 = Foo5161.Foo Foo5160.foo
