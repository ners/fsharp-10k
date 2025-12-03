namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo812 = Foo of Foo811 | Bar

[<RequireQualifiedAccess>]
module Foo812 =
    let foo: Foo812 = Foo812.Foo Foo811.foo
