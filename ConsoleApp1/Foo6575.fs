namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6575 = Foo of Foo6574 | Bar

[<RequireQualifiedAccess>]
module Foo6575 =
    let foo: Foo6575 = Foo6575.Foo Foo6574.foo
