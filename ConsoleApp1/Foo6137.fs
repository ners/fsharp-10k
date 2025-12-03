namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6137 = Foo of Foo6136 | Bar

[<RequireQualifiedAccess>]
module Foo6137 =
    let foo: Foo6137 = Foo6137.Foo Foo6136.foo
