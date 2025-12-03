namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7025 = Foo of Foo7024 | Bar

[<RequireQualifiedAccess>]
module Foo7025 =
    let foo: Foo7025 = Foo7025.Foo Foo7024.foo
