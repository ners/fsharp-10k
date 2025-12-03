namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7373 = Foo of Foo7372 | Bar

[<RequireQualifiedAccess>]
module Foo7373 =
    let foo: Foo7373 = Foo7373.Foo Foo7372.foo
