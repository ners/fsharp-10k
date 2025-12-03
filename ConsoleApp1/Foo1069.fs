namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1069 = Foo of Foo1068 | Bar

[<RequireQualifiedAccess>]
module Foo1069 =
    let foo: Foo1069 = Foo1069.Foo Foo1068.foo
