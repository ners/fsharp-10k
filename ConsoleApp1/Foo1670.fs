namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1670 = Foo of Foo1669 | Bar

[<RequireQualifiedAccess>]
module Foo1670 =
    let foo: Foo1670 = Foo1670.Foo Foo1669.foo
