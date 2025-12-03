namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7647 = Foo of Foo7646 | Bar

[<RequireQualifiedAccess>]
module Foo7647 =
    let foo: Foo7647 = Foo7647.Foo Foo7646.foo
