namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7465 = Foo of Foo7464 | Bar

[<RequireQualifiedAccess>]
module Foo7465 =
    let foo: Foo7465 = Foo7465.Foo Foo7464.foo
