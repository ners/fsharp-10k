namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7338 = Foo of Foo7337 | Bar

[<RequireQualifiedAccess>]
module Foo7338 =
    let foo: Foo7338 = Foo7338.Foo Foo7337.foo
