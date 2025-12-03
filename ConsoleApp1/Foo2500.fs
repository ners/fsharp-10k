namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2500 = Foo of Foo2499 | Bar

[<RequireQualifiedAccess>]
module Foo2500 =
    let foo: Foo2500 = Foo2500.Foo Foo2499.foo
