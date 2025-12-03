namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7026 = Foo of Foo7025 | Bar

[<RequireQualifiedAccess>]
module Foo7026 =
    let foo: Foo7026 = Foo7026.Foo Foo7025.foo
