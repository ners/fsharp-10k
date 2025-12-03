namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6222 = Foo of Foo6221 | Bar

[<RequireQualifiedAccess>]
module Foo6222 =
    let foo: Foo6222 = Foo6222.Foo Foo6221.foo
