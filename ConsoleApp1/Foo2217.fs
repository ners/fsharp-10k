namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2217 = Foo of Foo2216 | Bar

[<RequireQualifiedAccess>]
module Foo2217 =
    let foo: Foo2217 = Foo2217.Foo Foo2216.foo
