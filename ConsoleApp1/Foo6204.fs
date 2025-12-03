namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6204 = Foo of Foo6203 | Bar

[<RequireQualifiedAccess>]
module Foo6204 =
    let foo: Foo6204 = Foo6204.Foo Foo6203.foo
