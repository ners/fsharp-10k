namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4871 = Foo of Foo4870 | Bar

[<RequireQualifiedAccess>]
module Foo4871 =
    let foo: Foo4871 = Foo4871.Foo Foo4870.foo
