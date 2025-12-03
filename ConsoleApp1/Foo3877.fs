namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3877 = Foo of Foo3876 | Bar

[<RequireQualifiedAccess>]
module Foo3877 =
    let foo: Foo3877 = Foo3877.Foo Foo3876.foo
