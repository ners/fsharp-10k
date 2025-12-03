namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1877 = Foo of Foo1876 | Bar

[<RequireQualifiedAccess>]
module Foo1877 =
    let foo: Foo1877 = Foo1877.Foo Foo1876.foo
