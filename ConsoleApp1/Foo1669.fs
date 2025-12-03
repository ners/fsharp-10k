namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1669 = Foo of Foo1668 | Bar

[<RequireQualifiedAccess>]
module Foo1669 =
    let foo: Foo1669 = Foo1669.Foo Foo1668.foo
