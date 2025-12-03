namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2033 = Foo of Foo2032 | Bar

[<RequireQualifiedAccess>]
module Foo2033 =
    let foo: Foo2033 = Foo2033.Foo Foo2032.foo
