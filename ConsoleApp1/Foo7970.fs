namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7970 = Foo of Foo7969 | Bar

[<RequireQualifiedAccess>]
module Foo7970 =
    let foo: Foo7970 = Foo7970.Foo Foo7969.foo
