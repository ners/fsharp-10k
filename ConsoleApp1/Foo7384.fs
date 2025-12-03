namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7384 = Foo of Foo7383 | Bar

[<RequireQualifiedAccess>]
module Foo7384 =
    let foo: Foo7384 = Foo7384.Foo Foo7383.foo
