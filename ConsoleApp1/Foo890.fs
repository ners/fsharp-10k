namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo890 = Foo of Foo889 | Bar

[<RequireQualifiedAccess>]
module Foo890 =
    let foo: Foo890 = Foo890.Foo Foo889.foo
