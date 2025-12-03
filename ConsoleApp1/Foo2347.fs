namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2347 = Foo of Foo2346 | Bar

[<RequireQualifiedAccess>]
module Foo2347 =
    let foo: Foo2347 = Foo2347.Foo Foo2346.foo
