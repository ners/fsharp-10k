namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2101 = Foo of Foo2100 | Bar

[<RequireQualifiedAccess>]
module Foo2101 =
    let foo: Foo2101 = Foo2101.Foo Foo2100.foo
