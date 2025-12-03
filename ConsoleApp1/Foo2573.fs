namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2573 = Foo of Foo2572 | Bar

[<RequireQualifiedAccess>]
module Foo2573 =
    let foo: Foo2573 = Foo2573.Foo Foo2572.foo
