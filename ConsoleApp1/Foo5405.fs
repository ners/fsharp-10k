namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5405 = Foo of Foo5404 | Bar

[<RequireQualifiedAccess>]
module Foo5405 =
    let foo: Foo5405 = Foo5405.Foo Foo5404.foo
