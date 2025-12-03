namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7367 = Foo of Foo7366 | Bar

[<RequireQualifiedAccess>]
module Foo7367 =
    let foo: Foo7367 = Foo7367.Foo Foo7366.foo
