namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2232 = Foo of Foo2231 | Bar

[<RequireQualifiedAccess>]
module Foo2232 =
    let foo: Foo2232 = Foo2232.Foo Foo2231.foo
