namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4392 = Foo of Foo4391 | Bar

[<RequireQualifiedAccess>]
module Foo4392 =
    let foo: Foo4392 = Foo4392.Foo Foo4391.foo
