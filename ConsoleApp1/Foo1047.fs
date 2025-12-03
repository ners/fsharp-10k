namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1047 = Foo of Foo1046 | Bar

[<RequireQualifiedAccess>]
module Foo1047 =
    let foo: Foo1047 = Foo1047.Foo Foo1046.foo
