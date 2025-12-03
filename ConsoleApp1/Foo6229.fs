namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6229 = Foo of Foo6228 | Bar

[<RequireQualifiedAccess>]
module Foo6229 =
    let foo: Foo6229 = Foo6229.Foo Foo6228.foo
