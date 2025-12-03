namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2379 = Foo of Foo2378 | Bar

[<RequireQualifiedAccess>]
module Foo2379 =
    let foo: Foo2379 = Foo2379.Foo Foo2378.foo
