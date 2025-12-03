namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3300 = Foo of Foo3299 | Bar

[<RequireQualifiedAccess>]
module Foo3300 =
    let foo: Foo3300 = Foo3300.Foo Foo3299.foo
