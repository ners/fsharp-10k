namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7480 = Foo of Foo7479 | Bar

[<RequireQualifiedAccess>]
module Foo7480 =
    let foo: Foo7480 = Foo7480.Foo Foo7479.foo
