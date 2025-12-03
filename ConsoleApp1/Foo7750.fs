namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7750 = Foo of Foo7749 | Bar

[<RequireQualifiedAccess>]
module Foo7750 =
    let foo: Foo7750 = Foo7750.Foo Foo7749.foo
