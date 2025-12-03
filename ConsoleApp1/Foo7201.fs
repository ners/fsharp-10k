namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7201 = Foo of Foo7200 | Bar

[<RequireQualifiedAccess>]
module Foo7201 =
    let foo: Foo7201 = Foo7201.Foo Foo7200.foo
