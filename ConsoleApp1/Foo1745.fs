namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1745 = Foo of Foo1744 | Bar

[<RequireQualifiedAccess>]
module Foo1745 =
    let foo: Foo1745 = Foo1745.Foo Foo1744.foo
