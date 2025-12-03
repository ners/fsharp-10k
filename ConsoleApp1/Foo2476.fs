namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2476 = Foo of Foo2475 | Bar

[<RequireQualifiedAccess>]
module Foo2476 =
    let foo: Foo2476 = Foo2476.Foo Foo2475.foo
