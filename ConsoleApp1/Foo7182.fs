namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7182 = Foo of Foo7181 | Bar

[<RequireQualifiedAccess>]
module Foo7182 =
    let foo: Foo7182 = Foo7182.Foo Foo7181.foo
