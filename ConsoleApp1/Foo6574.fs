namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6574 = Foo of Foo6573 | Bar

[<RequireQualifiedAccess>]
module Foo6574 =
    let foo: Foo6574 = Foo6574.Foo Foo6573.foo
