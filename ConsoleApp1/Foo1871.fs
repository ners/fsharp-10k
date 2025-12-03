namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1871 = Foo of Foo1870 | Bar

[<RequireQualifiedAccess>]
module Foo1871 =
    let foo: Foo1871 = Foo1871.Foo Foo1870.foo
