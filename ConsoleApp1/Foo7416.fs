namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7416 = Foo of Foo7415 | Bar

[<RequireQualifiedAccess>]
module Foo7416 =
    let foo: Foo7416 = Foo7416.Foo Foo7415.foo
