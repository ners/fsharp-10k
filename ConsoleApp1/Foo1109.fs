namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1109 = Foo of Foo1108 | Bar

[<RequireQualifiedAccess>]
module Foo1109 =
    let foo: Foo1109 = Foo1109.Foo Foo1108.foo
