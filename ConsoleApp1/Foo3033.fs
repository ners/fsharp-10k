namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3033 = Foo of Foo3032 | Bar

[<RequireQualifiedAccess>]
module Foo3033 =
    let foo: Foo3033 = Foo3033.Foo Foo3032.foo
