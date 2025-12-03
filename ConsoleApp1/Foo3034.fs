namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3034 = Foo of Foo3033 | Bar

[<RequireQualifiedAccess>]
module Foo3034 =
    let foo: Foo3034 = Foo3034.Foo Foo3033.foo
