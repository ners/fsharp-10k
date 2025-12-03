namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6131 = Foo of Foo6130 | Bar

[<RequireQualifiedAccess>]
module Foo6131 =
    let foo: Foo6131 = Foo6131.Foo Foo6130.foo
