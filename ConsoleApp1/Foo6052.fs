namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6052 = Foo of Foo6051 | Bar

[<RequireQualifiedAccess>]
module Foo6052 =
    let foo: Foo6052 = Foo6052.Foo Foo6051.foo
