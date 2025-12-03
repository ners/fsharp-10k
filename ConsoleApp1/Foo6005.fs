namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6005 = Foo of Foo6004 | Bar

[<RequireQualifiedAccess>]
module Foo6005 =
    let foo: Foo6005 = Foo6005.Foo Foo6004.foo
