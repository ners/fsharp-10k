namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7421 = Foo of Foo7420 | Bar

[<RequireQualifiedAccess>]
module Foo7421 =
    let foo: Foo7421 = Foo7421.Foo Foo7420.foo
