namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7492 = Foo of Foo7491 | Bar

[<RequireQualifiedAccess>]
module Foo7492 =
    let foo: Foo7492 = Foo7492.Foo Foo7491.foo
