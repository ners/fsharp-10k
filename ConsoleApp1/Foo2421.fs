namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2421 = Foo of Foo2420 | Bar

[<RequireQualifiedAccess>]
module Foo2421 =
    let foo: Foo2421 = Foo2421.Foo Foo2420.foo
