namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7293 = Foo of Foo7292 | Bar

[<RequireQualifiedAccess>]
module Foo7293 =
    let foo: Foo7293 = Foo7293.Foo Foo7292.foo
