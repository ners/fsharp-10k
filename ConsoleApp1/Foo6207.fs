namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6207 = Foo of Foo6206 | Bar

[<RequireQualifiedAccess>]
module Foo6207 =
    let foo: Foo6207 = Foo6207.Foo Foo6206.foo
