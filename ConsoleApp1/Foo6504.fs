namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6504 = Foo of Foo6503 | Bar

[<RequireQualifiedAccess>]
module Foo6504 =
    let foo: Foo6504 = Foo6504.Foo Foo6503.foo
