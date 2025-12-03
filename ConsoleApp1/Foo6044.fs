namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6044 = Foo of Foo6043 | Bar

[<RequireQualifiedAccess>]
module Foo6044 =
    let foo: Foo6044 = Foo6044.Foo Foo6043.foo
