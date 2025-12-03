namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6521 = Foo of Foo6520 | Bar

[<RequireQualifiedAccess>]
module Foo6521 =
    let foo: Foo6521 = Foo6521.Foo Foo6520.foo
