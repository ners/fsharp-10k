namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6298 = Foo of Foo6297 | Bar

[<RequireQualifiedAccess>]
module Foo6298 =
    let foo: Foo6298 = Foo6298.Foo Foo6297.foo
