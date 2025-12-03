namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7401 = Foo of Foo7400 | Bar

[<RequireQualifiedAccess>]
module Foo7401 =
    let foo: Foo7401 = Foo7401.Foo Foo7400.foo
