namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7438 = Foo of Foo7437 | Bar

[<RequireQualifiedAccess>]
module Foo7438 =
    let foo: Foo7438 = Foo7438.Foo Foo7437.foo
