namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4040 = Foo of Foo4039 | Bar

[<RequireQualifiedAccess>]
module Foo4040 =
    let foo: Foo4040 = Foo4040.Foo Foo4039.foo
