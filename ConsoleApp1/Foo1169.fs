namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1169 = Foo of Foo1168 | Bar

[<RequireQualifiedAccess>]
module Foo1169 =
    let foo: Foo1169 = Foo1169.Foo Foo1168.foo
