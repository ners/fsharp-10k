namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1048 = Foo of Foo1047 | Bar

[<RequireQualifiedAccess>]
module Foo1048 =
    let foo: Foo1048 = Foo1048.Foo Foo1047.foo
