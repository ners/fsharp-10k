namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1873 = Foo of Foo1872 | Bar

[<RequireQualifiedAccess>]
module Foo1873 =
    let foo: Foo1873 = Foo1873.Foo Foo1872.foo
