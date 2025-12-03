namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6813 = Foo of Foo6812 | Bar

[<RequireQualifiedAccess>]
module Foo6813 =
    let foo: Foo6813 = Foo6813.Foo Foo6812.foo
