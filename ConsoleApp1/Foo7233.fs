namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7233 = Foo of Foo7232 | Bar

[<RequireQualifiedAccess>]
module Foo7233 =
    let foo: Foo7233 = Foo7233.Foo Foo7232.foo
