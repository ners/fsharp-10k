namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1719 = Foo of Foo1718 | Bar

[<RequireQualifiedAccess>]
module Foo1719 =
    let foo: Foo1719 = Foo1719.Foo Foo1718.foo
