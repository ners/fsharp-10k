namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2218 = Foo of Foo2217 | Bar

[<RequireQualifiedAccess>]
module Foo2218 =
    let foo: Foo2218 = Foo2218.Foo Foo2217.foo
