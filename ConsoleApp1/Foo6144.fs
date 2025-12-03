namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6144 = Foo of Foo6143 | Bar

[<RequireQualifiedAccess>]
module Foo6144 =
    let foo: Foo6144 = Foo6144.Foo Foo6143.foo
