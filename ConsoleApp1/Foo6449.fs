namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6449 = Foo of Foo6448 | Bar

[<RequireQualifiedAccess>]
module Foo6449 =
    let foo: Foo6449 = Foo6449.Foo Foo6448.foo
