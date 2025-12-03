namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7601 = Foo of Foo7600 | Bar

[<RequireQualifiedAccess>]
module Foo7601 =
    let foo: Foo7601 = Foo7601.Foo Foo7600.foo
