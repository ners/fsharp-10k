namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7548 = Foo of Foo7547 | Bar

[<RequireQualifiedAccess>]
module Foo7548 =
    let foo: Foo7548 = Foo7548.Foo Foo7547.foo
