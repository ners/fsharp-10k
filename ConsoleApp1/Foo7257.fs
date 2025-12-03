namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7257 = Foo of Foo7256 | Bar

[<RequireQualifiedAccess>]
module Foo7257 =
    let foo: Foo7257 = Foo7257.Foo Foo7256.foo
