namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6209 = Foo of Foo6208 | Bar

[<RequireQualifiedAccess>]
module Foo6209 =
    let foo: Foo6209 = Foo6209.Foo Foo6208.foo
