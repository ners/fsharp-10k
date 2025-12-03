namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4406 = Foo of Foo4405 | Bar

[<RequireQualifiedAccess>]
module Foo4406 =
    let foo: Foo4406 = Foo4406.Foo Foo4405.foo
