namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7821 = Foo of Foo7820 | Bar

[<RequireQualifiedAccess>]
module Foo7821 =
    let foo: Foo7821 = Foo7821.Foo Foo7820.foo
