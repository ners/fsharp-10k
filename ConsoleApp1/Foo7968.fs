namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7968 = Foo of Foo7967 | Bar

[<RequireQualifiedAccess>]
module Foo7968 =
    let foo: Foo7968 = Foo7968.Foo Foo7967.foo
