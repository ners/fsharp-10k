namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6353 = Foo of Foo6352 | Bar

[<RequireQualifiedAccess>]
module Foo6353 =
    let foo: Foo6353 = Foo6353.Foo Foo6352.foo
