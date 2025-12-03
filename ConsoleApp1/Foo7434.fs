namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7434 = Foo of Foo7433 | Bar

[<RequireQualifiedAccess>]
module Foo7434 =
    let foo: Foo7434 = Foo7434.Foo Foo7433.foo
