namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7460 = Foo of Foo7459 | Bar

[<RequireQualifiedAccess>]
module Foo7460 =
    let foo: Foo7460 = Foo7460.Foo Foo7459.foo
