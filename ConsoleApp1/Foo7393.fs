namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7393 = Foo of Foo7392 | Bar

[<RequireQualifiedAccess>]
module Foo7393 =
    let foo: Foo7393 = Foo7393.Foo Foo7392.foo
