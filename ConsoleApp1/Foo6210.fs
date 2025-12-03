namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6210 = Foo of Foo6209 | Bar

[<RequireQualifiedAccess>]
module Foo6210 =
    let foo: Foo6210 = Foo6210.Foo Foo6209.foo
