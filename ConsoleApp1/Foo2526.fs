namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2526 = Foo of Foo2525 | Bar

[<RequireQualifiedAccess>]
module Foo2526 =
    let foo: Foo2526 = Foo2526.Foo Foo2525.foo
