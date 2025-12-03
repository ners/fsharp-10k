namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7686 = Foo of Foo7685 | Bar

[<RequireQualifiedAccess>]
module Foo7686 =
    let foo: Foo7686 = Foo7686.Foo Foo7685.foo
