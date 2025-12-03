namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1792 = Foo of Foo1791 | Bar

[<RequireQualifiedAccess>]
module Foo1792 =
    let foo: Foo1792 = Foo1792.Foo Foo1791.foo
