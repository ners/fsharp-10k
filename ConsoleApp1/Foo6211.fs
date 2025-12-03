namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6211 = Foo of Foo6210 | Bar

[<RequireQualifiedAccess>]
module Foo6211 =
    let foo: Foo6211 = Foo6211.Foo Foo6210.foo
