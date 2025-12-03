namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7794 = Foo of Foo7793 | Bar

[<RequireQualifiedAccess>]
module Foo7794 =
    let foo: Foo7794 = Foo7794.Foo Foo7793.foo
