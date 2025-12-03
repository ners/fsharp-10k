namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2386 = Foo of Foo2385 | Bar

[<RequireQualifiedAccess>]
module Foo2386 =
    let foo: Foo2386 = Foo2386.Foo Foo2385.foo
