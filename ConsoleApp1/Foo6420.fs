namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6420 = Foo of Foo6419 | Bar

[<RequireQualifiedAccess>]
module Foo6420 =
    let foo: Foo6420 = Foo6420.Foo Foo6419.foo
