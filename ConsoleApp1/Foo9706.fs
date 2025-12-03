namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9706 = Foo of Foo9705 | Bar

[<RequireQualifiedAccess>]
module Foo9706 =
    let foo: Foo9706 = Foo9706.Foo Foo9705.foo
