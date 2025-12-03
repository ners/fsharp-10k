namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1668 = Foo of Foo1667 | Bar

[<RequireQualifiedAccess>]
module Foo1668 =
    let foo: Foo1668 = Foo1668.Foo Foo1667.foo
