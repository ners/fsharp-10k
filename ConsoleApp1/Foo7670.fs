namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7670 = Foo of Foo7669 | Bar

[<RequireQualifiedAccess>]
module Foo7670 =
    let foo: Foo7670 = Foo7670.Foo Foo7669.foo
