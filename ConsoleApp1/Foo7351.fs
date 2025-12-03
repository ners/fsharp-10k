namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7351 = Foo of Foo7350 | Bar

[<RequireQualifiedAccess>]
module Foo7351 =
    let foo: Foo7351 = Foo7351.Foo Foo7350.foo
