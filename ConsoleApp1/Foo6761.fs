namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6761 = Foo of Foo6760 | Bar

[<RequireQualifiedAccess>]
module Foo6761 =
    let foo: Foo6761 = Foo6761.Foo Foo6760.foo
