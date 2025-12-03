namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1870 = Foo of Foo1869 | Bar

[<RequireQualifiedAccess>]
module Foo1870 =
    let foo: Foo1870 = Foo1870.Foo Foo1869.foo
