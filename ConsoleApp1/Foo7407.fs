namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7407 = Foo of Foo7406 | Bar

[<RequireQualifiedAccess>]
module Foo7407 =
    let foo: Foo7407 = Foo7407.Foo Foo7406.foo
