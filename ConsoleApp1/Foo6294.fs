namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6294 = Foo of Foo6293 | Bar

[<RequireQualifiedAccess>]
module Foo6294 =
    let foo: Foo6294 = Foo6294.Foo Foo6293.foo
