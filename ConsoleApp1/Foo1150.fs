namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1150 = Foo of Foo1149 | Bar

[<RequireQualifiedAccess>]
module Foo1150 =
    let foo: Foo1150 = Foo1150.Foo Foo1149.foo
