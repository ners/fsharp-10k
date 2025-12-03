namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7559 = Foo of Foo7558 | Bar

[<RequireQualifiedAccess>]
module Foo7559 =
    let foo: Foo7559 = Foo7559.Foo Foo7558.foo
