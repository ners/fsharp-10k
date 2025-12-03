namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5404 = Foo of Foo5403 | Bar

[<RequireQualifiedAccess>]
module Foo5404 =
    let foo: Foo5404 = Foo5404.Foo Foo5403.foo
