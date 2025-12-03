namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7305 = Foo of Foo7304 | Bar

[<RequireQualifiedAccess>]
module Foo7305 =
    let foo: Foo7305 = Foo7305.Foo Foo7304.foo
