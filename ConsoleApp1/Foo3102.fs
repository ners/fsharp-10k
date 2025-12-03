namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3102 = Foo of Foo3101 | Bar

[<RequireQualifiedAccess>]
module Foo3102 =
    let foo: Foo3102 = Foo3102.Foo Foo3101.foo
