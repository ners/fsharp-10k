namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2117 = Foo of Foo2116 | Bar

[<RequireQualifiedAccess>]
module Foo2117 =
    let foo: Foo2117 = Foo2117.Foo Foo2116.foo
