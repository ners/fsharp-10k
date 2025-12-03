namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7506 = Foo of Foo7505 | Bar

[<RequireQualifiedAccess>]
module Foo7506 =
    let foo: Foo7506 = Foo7506.Foo Foo7505.foo
