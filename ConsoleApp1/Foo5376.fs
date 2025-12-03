namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5376 = Foo of Foo5375 | Bar

[<RequireQualifiedAccess>]
module Foo5376 =
    let foo: Foo5376 = Foo5376.Foo Foo5375.foo
