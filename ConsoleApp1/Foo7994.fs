namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7994 = Foo of Foo7993 | Bar

[<RequireQualifiedAccess>]
module Foo7994 =
    let foo: Foo7994 = Foo7994.Foo Foo7993.foo
