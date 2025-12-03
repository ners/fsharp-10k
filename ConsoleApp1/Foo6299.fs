namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6299 = Foo of Foo6298 | Bar

[<RequireQualifiedAccess>]
module Foo6299 =
    let foo: Foo6299 = Foo6299.Foo Foo6298.foo
