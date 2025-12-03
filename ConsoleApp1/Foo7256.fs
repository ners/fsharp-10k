namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7256 = Foo of Foo7255 | Bar

[<RequireQualifiedAccess>]
module Foo7256 =
    let foo: Foo7256 = Foo7256.Foo Foo7255.foo
