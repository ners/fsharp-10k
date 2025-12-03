namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2524 = Foo of Foo2523 | Bar

[<RequireQualifiedAccess>]
module Foo2524 =
    let foo: Foo2524 = Foo2524.Foo Foo2523.foo
