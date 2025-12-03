namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1791 = Foo of Foo1790 | Bar

[<RequireQualifiedAccess>]
module Foo1791 =
    let foo: Foo1791 = Foo1791.Foo Foo1790.foo
