namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2054 = Foo of Foo2053 | Bar

[<RequireQualifiedAccess>]
module Foo2054 =
    let foo: Foo2054 = Foo2054.Foo Foo2053.foo
