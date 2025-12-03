namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6006 = Foo of Foo6005 | Bar

[<RequireQualifiedAccess>]
module Foo6006 =
    let foo: Foo6006 = Foo6006.Foo Foo6005.foo
