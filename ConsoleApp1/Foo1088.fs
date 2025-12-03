namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1088 = Foo of Foo1087 | Bar

[<RequireQualifiedAccess>]
module Foo1088 =
    let foo: Foo1088 = Foo1088.Foo Foo1087.foo
