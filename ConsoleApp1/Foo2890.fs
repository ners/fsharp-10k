namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2890 = Foo of Foo2889 | Bar

[<RequireQualifiedAccess>]
module Foo2890 =
    let foo: Foo2890 = Foo2890.Foo Foo2889.foo
