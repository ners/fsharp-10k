namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2529 = Foo of Foo2528 | Bar

[<RequireQualifiedAccess>]
module Foo2529 =
    let foo: Foo2529 = Foo2529.Foo Foo2528.foo
