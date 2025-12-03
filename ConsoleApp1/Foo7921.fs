namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7921 = Foo of Foo7920 | Bar

[<RequireQualifiedAccess>]
module Foo7921 =
    let foo: Foo7921 = Foo7921.Foo Foo7920.foo
