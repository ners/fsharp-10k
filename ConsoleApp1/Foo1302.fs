namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1302 = Foo of Foo1301 | Bar

[<RequireQualifiedAccess>]
module Foo1302 =
    let foo: Foo1302 = Foo1302.Foo Foo1301.foo
