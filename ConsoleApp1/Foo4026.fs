namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4026 = Foo of Foo4025 | Bar

[<RequireQualifiedAccess>]
module Foo4026 =
    let foo: Foo4026 = Foo4026.Foo Foo4025.foo
