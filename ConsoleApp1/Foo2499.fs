namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2499 = Foo of Foo2498 | Bar

[<RequireQualifiedAccess>]
module Foo2499 =
    let foo: Foo2499 = Foo2499.Foo Foo2498.foo
