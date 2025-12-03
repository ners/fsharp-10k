namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6116 = Foo of Foo6115 | Bar

[<RequireQualifiedAccess>]
module Foo6116 =
    let foo: Foo6116 = Foo6116.Foo Foo6115.foo
