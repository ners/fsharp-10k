namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6247 = Foo of Foo6246 | Bar

[<RequireQualifiedAccess>]
module Foo6247 =
    let foo: Foo6247 = Foo6247.Foo Foo6246.foo
