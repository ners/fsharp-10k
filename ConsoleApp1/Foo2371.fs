namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2371 = Foo of Foo2370 | Bar

[<RequireQualifiedAccess>]
module Foo2371 =
    let foo: Foo2371 = Foo2371.Foo Foo2370.foo
