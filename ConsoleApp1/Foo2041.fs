namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2041 = Foo of Foo2040 | Bar

[<RequireQualifiedAccess>]
module Foo2041 =
    let foo: Foo2041 = Foo2041.Foo Foo2040.foo
