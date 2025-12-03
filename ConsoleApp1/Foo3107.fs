namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3107 = Foo of Foo3106 | Bar

[<RequireQualifiedAccess>]
module Foo3107 =
    let foo: Foo3107 = Foo3107.Foo Foo3106.foo
