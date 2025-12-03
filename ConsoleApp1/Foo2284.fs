namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2284 = Foo of Foo2283 | Bar

[<RequireQualifiedAccess>]
module Foo2284 =
    let foo: Foo2284 = Foo2284.Foo Foo2283.foo
