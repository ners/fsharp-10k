namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1890 = Foo of Foo1889 | Bar

[<RequireQualifiedAccess>]
module Foo1890 =
    let foo: Foo1890 = Foo1890.Foo Foo1889.foo
