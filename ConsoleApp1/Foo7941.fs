namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7941 = Foo of Foo7940 | Bar

[<RequireQualifiedAccess>]
module Foo7941 =
    let foo: Foo7941 = Foo7941.Foo Foo7940.foo
