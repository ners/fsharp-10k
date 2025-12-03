namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2123 = Foo of Foo2122 | Bar

[<RequireQualifiedAccess>]
module Foo2123 =
    let foo: Foo2123 = Foo2123.Foo Foo2122.foo
