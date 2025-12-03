namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2805 = Foo of Foo2804 | Bar

[<RequireQualifiedAccess>]
module Foo2805 =
    let foo: Foo2805 = Foo2805.Foo Foo2804.foo
