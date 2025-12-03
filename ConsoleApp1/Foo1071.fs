namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1071 = Foo of Foo1070 | Bar

[<RequireQualifiedAccess>]
module Foo1071 =
    let foo: Foo1071 = Foo1071.Foo Foo1070.foo
