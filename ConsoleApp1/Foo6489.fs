namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6489 = Foo of Foo6488 | Bar

[<RequireQualifiedAccess>]
module Foo6489 =
    let foo: Foo6489 = Foo6489.Foo Foo6488.foo
