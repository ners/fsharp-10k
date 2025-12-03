namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7178 = Foo of Foo7177 | Bar

[<RequireQualifiedAccess>]
module Foo7178 =
    let foo: Foo7178 = Foo7178.Foo Foo7177.foo
