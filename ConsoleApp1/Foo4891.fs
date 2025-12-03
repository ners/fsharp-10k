namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4891 = Foo of Foo4890 | Bar

[<RequireQualifiedAccess>]
module Foo4891 =
    let foo: Foo4891 = Foo4891.Foo Foo4890.foo
