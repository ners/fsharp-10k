namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7969 = Foo of Foo7968 | Bar

[<RequireQualifiedAccess>]
module Foo7969 =
    let foo: Foo7969 = Foo7969.Foo Foo7968.foo
