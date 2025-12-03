namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6822 = Foo of Foo6821 | Bar

[<RequireQualifiedAccess>]
module Foo6822 =
    let foo: Foo6822 = Foo6822.Foo Foo6821.foo
