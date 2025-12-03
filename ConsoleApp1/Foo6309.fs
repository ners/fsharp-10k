namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6309 = Foo of Foo6308 | Bar

[<RequireQualifiedAccess>]
module Foo6309 =
    let foo: Foo6309 = Foo6309.Foo Foo6308.foo
