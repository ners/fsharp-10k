namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6556 = Foo of Foo6555 | Bar

[<RequireQualifiedAccess>]
module Foo6556 =
    let foo: Foo6556 = Foo6556.Foo Foo6555.foo
