namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2983 = Foo of Foo2982 | Bar

[<RequireQualifiedAccess>]
module Foo2983 =
    let foo: Foo2983 = Foo2983.Foo Foo2982.foo
