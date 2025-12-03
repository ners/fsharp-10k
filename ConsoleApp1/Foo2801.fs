namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2801 = Foo of Foo2800 | Bar

[<RequireQualifiedAccess>]
module Foo2801 =
    let foo: Foo2801 = Foo2801.Foo Foo2800.foo
