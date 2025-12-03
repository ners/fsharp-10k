namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7181 = Foo of Foo7180 | Bar

[<RequireQualifiedAccess>]
module Foo7181 =
    let foo: Foo7181 = Foo7181.Foo Foo7180.foo
