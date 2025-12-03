namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7631 = Foo of Foo7630 | Bar

[<RequireQualifiedAccess>]
module Foo7631 =
    let foo: Foo7631 = Foo7631.Foo Foo7630.foo
