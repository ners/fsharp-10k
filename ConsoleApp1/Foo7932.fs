namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7932 = Foo of Foo7931 | Bar

[<RequireQualifiedAccess>]
module Foo7932 =
    let foo: Foo7932 = Foo7932.Foo Foo7931.foo
