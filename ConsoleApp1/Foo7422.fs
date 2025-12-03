namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7422 = Foo of Foo7421 | Bar

[<RequireQualifiedAccess>]
module Foo7422 =
    let foo: Foo7422 = Foo7422.Foo Foo7421.foo
