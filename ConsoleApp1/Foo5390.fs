namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5390 = Foo of Foo5389 | Bar

[<RequireQualifiedAccess>]
module Foo5390 =
    let foo: Foo5390 = Foo5390.Foo Foo5389.foo
