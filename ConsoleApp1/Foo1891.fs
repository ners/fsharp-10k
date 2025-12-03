namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1891 = Foo of Foo1890 | Bar

[<RequireQualifiedAccess>]
module Foo1891 =
    let foo: Foo1891 = Foo1891.Foo Foo1890.foo
