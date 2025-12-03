namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6442 = Foo of Foo6441 | Bar

[<RequireQualifiedAccess>]
module Foo6442 =
    let foo: Foo6442 = Foo6442.Foo Foo6441.foo
