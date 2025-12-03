namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7485 = Foo of Foo7484 | Bar

[<RequireQualifiedAccess>]
module Foo7485 =
    let foo: Foo7485 = Foo7485.Foo Foo7484.foo
