namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3101 = Foo of Foo3100 | Bar

[<RequireQualifiedAccess>]
module Foo3101 =
    let foo: Foo3101 = Foo3101.Foo Foo3100.foo
