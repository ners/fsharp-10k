namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7439 = Foo of Foo7438 | Bar

[<RequireQualifiedAccess>]
module Foo7439 =
    let foo: Foo7439 = Foo7439.Foo Foo7438.foo
