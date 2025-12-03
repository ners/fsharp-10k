namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1061 = Foo of Foo1060 | Bar

[<RequireQualifiedAccess>]
module Foo1061 =
    let foo: Foo1061 = Foo1061.Foo Foo1060.foo
