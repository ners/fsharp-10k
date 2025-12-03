namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3008 = Foo of Foo3007 | Bar

[<RequireQualifiedAccess>]
module Foo3008 =
    let foo: Foo3008 = Foo3008.Foo Foo3007.foo
