namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7549 = Foo of Foo7548 | Bar

[<RequireQualifiedAccess>]
module Foo7549 =
    let foo: Foo7549 = Foo7549.Foo Foo7548.foo
