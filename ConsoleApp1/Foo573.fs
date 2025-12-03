namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo573 = Foo of Foo572 | Bar

[<RequireQualifiedAccess>]
module Foo573 =
    let foo: Foo573 = Foo573.Foo Foo572.foo
