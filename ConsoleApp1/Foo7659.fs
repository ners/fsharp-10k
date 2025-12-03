namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7659 = Foo of Foo7658 | Bar

[<RequireQualifiedAccess>]
module Foo7659 =
    let foo: Foo7659 = Foo7659.Foo Foo7658.foo
