namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2130 = Foo of Foo2129 | Bar

[<RequireQualifiedAccess>]
module Foo2130 =
    let foo: Foo2130 = Foo2130.Foo Foo2129.foo
