namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1893 = Foo of Foo1892 | Bar

[<RequireQualifiedAccess>]
module Foo1893 =
    let foo: Foo1893 = Foo1893.Foo Foo1892.foo
