namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6650 = Foo of Foo6649 | Bar

[<RequireQualifiedAccess>]
module Foo6650 =
    let foo: Foo6650 = Foo6650.Foo Foo6649.foo
