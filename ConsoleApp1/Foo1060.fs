namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1060 = Foo of Foo1059 | Bar

[<RequireQualifiedAccess>]
module Foo1060 =
    let foo: Foo1060 = Foo1060.Foo Foo1059.foo
