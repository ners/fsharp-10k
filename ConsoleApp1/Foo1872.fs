namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1872 = Foo of Foo1871 | Bar

[<RequireQualifiedAccess>]
module Foo1872 =
    let foo: Foo1872 = Foo1872.Foo Foo1871.foo
