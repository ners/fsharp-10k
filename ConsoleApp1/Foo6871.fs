namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6871 = Foo of Foo6870 | Bar

[<RequireQualifiedAccess>]
module Foo6871 =
    let foo: Foo6871 = Foo6871.Foo Foo6870.foo
