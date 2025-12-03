namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7368 = Foo of Foo7367 | Bar

[<RequireQualifiedAccess>]
module Foo7368 =
    let foo: Foo7368 = Foo7368.Foo Foo7367.foo
