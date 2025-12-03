namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2324 = Foo of Foo2323 | Bar

[<RequireQualifiedAccess>]
module Foo2324 =
    let foo: Foo2324 = Foo2324.Foo Foo2323.foo
