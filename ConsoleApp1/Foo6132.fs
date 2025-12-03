namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6132 = Foo of Foo6131 | Bar

[<RequireQualifiedAccess>]
module Foo6132 =
    let foo: Foo6132 = Foo6132.Foo Foo6131.foo
