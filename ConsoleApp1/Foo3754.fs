namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3754 = Foo of Foo3753 | Bar

[<RequireQualifiedAccess>]
module Foo3754 =
    let foo: Foo3754 = Foo3754.Foo Foo3753.foo
