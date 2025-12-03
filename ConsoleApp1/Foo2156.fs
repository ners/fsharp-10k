namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2156 = Foo of Foo2155 | Bar

[<RequireQualifiedAccess>]
module Foo2156 =
    let foo: Foo2156 = Foo2156.Foo Foo2155.foo
