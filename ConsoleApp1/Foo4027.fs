namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4027 = Foo of Foo4026 | Bar

[<RequireQualifiedAccess>]
module Foo4027 =
    let foo: Foo4027 = Foo4027.Foo Foo4026.foo
