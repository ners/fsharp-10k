namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7555 = Foo of Foo7554 | Bar

[<RequireQualifiedAccess>]
module Foo7555 =
    let foo: Foo7555 = Foo7555.Foo Foo7554.foo
