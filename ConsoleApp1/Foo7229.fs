namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7229 = Foo of Foo7228 | Bar

[<RequireQualifiedAccess>]
module Foo7229 =
    let foo: Foo7229 = Foo7229.Foo Foo7228.foo
