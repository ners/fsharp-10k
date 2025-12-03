namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo516 = Foo of Foo515 | Bar

[<RequireQualifiedAccess>]
module Foo516 =
    let foo: Foo516 = Foo516.Foo Foo515.foo
