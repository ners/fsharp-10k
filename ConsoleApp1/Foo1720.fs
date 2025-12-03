namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1720 = Foo of Foo1719 | Bar

[<RequireQualifiedAccess>]
module Foo1720 =
    let foo: Foo1720 = Foo1720.Foo Foo1719.foo
