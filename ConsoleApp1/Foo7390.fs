namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7390 = Foo of Foo7389 | Bar

[<RequireQualifiedAccess>]
module Foo7390 =
    let foo: Foo7390 = Foo7390.Foo Foo7389.foo
