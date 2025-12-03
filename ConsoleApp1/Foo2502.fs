namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2502 = Foo of Foo2501 | Bar

[<RequireQualifiedAccess>]
module Foo2502 =
    let foo: Foo2502 = Foo2502.Foo Foo2501.foo
