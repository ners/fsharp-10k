namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7310 = Foo of Foo7309 | Bar

[<RequireQualifiedAccess>]
module Foo7310 =
    let foo: Foo7310 = Foo7310.Foo Foo7309.foo
