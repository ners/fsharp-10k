namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7332 = Foo of Foo7331 | Bar

[<RequireQualifiedAccess>]
module Foo7332 =
    let foo: Foo7332 = Foo7332.Foo Foo7331.foo
