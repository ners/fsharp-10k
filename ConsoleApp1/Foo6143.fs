namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6143 = Foo of Foo6142 | Bar

[<RequireQualifiedAccess>]
module Foo6143 =
    let foo: Foo6143 = Foo6143.Foo Foo6142.foo
