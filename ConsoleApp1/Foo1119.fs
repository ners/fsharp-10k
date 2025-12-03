namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1119 = Foo of Foo1118 | Bar

[<RequireQualifiedAccess>]
module Foo1119 =
    let foo: Foo1119 = Foo1119.Foo Foo1118.foo
