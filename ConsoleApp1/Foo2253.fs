namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2253 = Foo of Foo2252 | Bar

[<RequireQualifiedAccess>]
module Foo2253 =
    let foo: Foo2253 = Foo2253.Foo Foo2252.foo
