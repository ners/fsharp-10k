namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6275 = Foo of Foo6274 | Bar

[<RequireQualifiedAccess>]
module Foo6275 =
    let foo: Foo6275 = Foo6275.Foo Foo6274.foo
