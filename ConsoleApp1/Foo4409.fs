namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4409 = Foo of Foo4408 | Bar

[<RequireQualifiedAccess>]
module Foo4409 =
    let foo: Foo4409 = Foo4409.Foo Foo4408.foo
