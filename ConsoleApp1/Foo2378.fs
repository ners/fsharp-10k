namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2378 = Foo of Foo2377 | Bar

[<RequireQualifiedAccess>]
module Foo2378 =
    let foo: Foo2378 = Foo2378.Foo Foo2377.foo
