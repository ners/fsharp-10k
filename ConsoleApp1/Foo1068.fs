namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1068 = Foo of Foo1067 | Bar

[<RequireQualifiedAccess>]
module Foo1068 =
    let foo: Foo1068 = Foo1068.Foo Foo1067.foo
