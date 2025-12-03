namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2138 = Foo of Foo2137 | Bar

[<RequireQualifiedAccess>]
module Foo2138 =
    let foo: Foo2138 = Foo2138.Foo Foo2137.foo
