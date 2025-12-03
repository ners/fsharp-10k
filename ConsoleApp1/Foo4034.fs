namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4034 = Foo of Foo4033 | Bar

[<RequireQualifiedAccess>]
module Foo4034 =
    let foo: Foo4034 = Foo4034.Foo Foo4033.foo
