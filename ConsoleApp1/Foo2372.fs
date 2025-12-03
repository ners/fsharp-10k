namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2372 = Foo of Foo2371 | Bar

[<RequireQualifiedAccess>]
module Foo2372 =
    let foo: Foo2372 = Foo2372.Foo Foo2371.foo
