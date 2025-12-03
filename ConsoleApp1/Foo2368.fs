namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2368 = Foo of Foo2367 | Bar

[<RequireQualifiedAccess>]
module Foo2368 =
    let foo: Foo2368 = Foo2368.Foo Foo2367.foo
