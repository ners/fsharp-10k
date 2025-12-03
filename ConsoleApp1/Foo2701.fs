namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2701 = Foo of Foo2700 | Bar

[<RequireQualifiedAccess>]
module Foo2701 =
    let foo: Foo2701 = Foo2701.Foo Foo2700.foo
