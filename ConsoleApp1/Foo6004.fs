namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6004 = Foo of Foo6003 | Bar

[<RequireQualifiedAccess>]
module Foo6004 =
    let foo: Foo6004 = Foo6004.Foo Foo6003.foo
