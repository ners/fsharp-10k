namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1301 = Foo of Foo1300 | Bar

[<RequireQualifiedAccess>]
module Foo1301 =
    let foo: Foo1301 = Foo1301.Foo Foo1300.foo
