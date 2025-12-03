namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7781 = Foo of Foo7780 | Bar

[<RequireQualifiedAccess>]
module Foo7781 =
    let foo: Foo7781 = Foo7781.Foo Foo7780.foo
