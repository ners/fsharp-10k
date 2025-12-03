namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6121 = Foo of Foo6120 | Bar

[<RequireQualifiedAccess>]
module Foo6121 =
    let foo: Foo6121 = Foo6121.Foo Foo6120.foo
