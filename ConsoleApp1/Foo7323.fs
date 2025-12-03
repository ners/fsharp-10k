namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7323 = Foo of Foo7322 | Bar

[<RequireQualifiedAccess>]
module Foo7323 =
    let foo: Foo7323 = Foo7323.Foo Foo7322.foo
