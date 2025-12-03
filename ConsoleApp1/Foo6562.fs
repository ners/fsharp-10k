namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6562 = Foo of Foo6561 | Bar

[<RequireQualifiedAccess>]
module Foo6562 =
    let foo: Foo6562 = Foo6562.Foo Foo6561.foo
