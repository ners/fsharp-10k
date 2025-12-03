namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2176 = Foo of Foo2175 | Bar

[<RequireQualifiedAccess>]
module Foo2176 =
    let foo: Foo2176 = Foo2176.Foo Foo2175.foo
