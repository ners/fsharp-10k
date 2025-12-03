namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7511 = Foo of Foo7510 | Bar

[<RequireQualifiedAccess>]
module Foo7511 =
    let foo: Foo7511 = Foo7511.Foo Foo7510.foo
