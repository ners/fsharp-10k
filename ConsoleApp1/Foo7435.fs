namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7435 = Foo of Foo7434 | Bar

[<RequireQualifiedAccess>]
module Foo7435 =
    let foo: Foo7435 = Foo7435.Foo Foo7434.foo
