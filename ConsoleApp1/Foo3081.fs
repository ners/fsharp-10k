namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3081 = Foo of Foo3080 | Bar

[<RequireQualifiedAccess>]
module Foo3081 =
    let foo: Foo3081 = Foo3081.Foo Foo3080.foo
