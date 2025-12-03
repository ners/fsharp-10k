namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7487 = Foo of Foo7486 | Bar

[<RequireQualifiedAccess>]
module Foo7487 =
    let foo: Foo7487 = Foo7487.Foo Foo7486.foo
