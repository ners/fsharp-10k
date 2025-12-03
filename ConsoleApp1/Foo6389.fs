namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6389 = Foo of Foo6388 | Bar

[<RequireQualifiedAccess>]
module Foo6389 =
    let foo: Foo6389 = Foo6389.Foo Foo6388.foo
