namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7314 = Foo of Foo7313 | Bar

[<RequireQualifiedAccess>]
module Foo7314 =
    let foo: Foo7314 = Foo7314.Foo Foo7313.foo
