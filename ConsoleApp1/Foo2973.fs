namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2973 = Foo of Foo2972 | Bar

[<RequireQualifiedAccess>]
module Foo2973 =
    let foo: Foo2973 = Foo2973.Foo Foo2972.foo
