namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6452 = Foo of Foo6451 | Bar

[<RequireQualifiedAccess>]
module Foo6452 =
    let foo: Foo6452 = Foo6452.Foo Foo6451.foo
