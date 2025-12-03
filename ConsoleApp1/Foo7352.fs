namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7352 = Foo of Foo7351 | Bar

[<RequireQualifiedAccess>]
module Foo7352 =
    let foo: Foo7352 = Foo7352.Foo Foo7351.foo
