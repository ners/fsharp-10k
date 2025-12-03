namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6561 = Foo of Foo6560 | Bar

[<RequireQualifiedAccess>]
module Foo6561 =
    let foo: Foo6561 = Foo6561.Foo Foo6560.foo
