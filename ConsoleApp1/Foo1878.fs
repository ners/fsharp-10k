namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1878 = Foo of Foo1877 | Bar

[<RequireQualifiedAccess>]
module Foo1878 =
    let foo: Foo1878 = Foo1878.Foo Foo1877.foo
