namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6450 = Foo of Foo6449 | Bar

[<RequireQualifiedAccess>]
module Foo6450 =
    let foo: Foo6450 = Foo6450.Foo Foo6449.foo
