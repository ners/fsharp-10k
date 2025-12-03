namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2166 = Foo of Foo2165 | Bar

[<RequireQualifiedAccess>]
module Foo2166 =
    let foo: Foo2166 = Foo2166.Foo Foo2165.foo
