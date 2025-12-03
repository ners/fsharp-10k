namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6812 = Foo of Foo6811 | Bar

[<RequireQualifiedAccess>]
module Foo6812 =
    let foo: Foo6812 = Foo6812.Foo Foo6811.foo
