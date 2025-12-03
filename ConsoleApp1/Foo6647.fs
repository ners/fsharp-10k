namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6647 = Foo of Foo6646 | Bar

[<RequireQualifiedAccess>]
module Foo6647 =
    let foo: Foo6647 = Foo6647.Foo Foo6646.foo
