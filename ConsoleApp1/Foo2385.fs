namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2385 = Foo of Foo2384 | Bar

[<RequireQualifiedAccess>]
module Foo2385 =
    let foo: Foo2385 = Foo2385.Foo Foo2384.foo
