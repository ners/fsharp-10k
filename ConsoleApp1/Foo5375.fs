namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5375 = Foo of Foo5374 | Bar

[<RequireQualifiedAccess>]
module Foo5375 =
    let foo: Foo5375 = Foo5375.Foo Foo5374.foo
