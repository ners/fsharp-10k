namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6045 = Foo of Foo6044 | Bar

[<RequireQualifiedAccess>]
module Foo6045 =
    let foo: Foo6045 = Foo6045.Foo Foo6044.foo
