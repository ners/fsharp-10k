namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7204 = Foo of Foo7203 | Bar

[<RequireQualifiedAccess>]
module Foo7204 =
    let foo: Foo7204 = Foo7204.Foo Foo7203.foo
