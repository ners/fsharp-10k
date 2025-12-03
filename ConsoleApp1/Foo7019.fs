namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7019 = Foo of Foo7018 | Bar

[<RequireQualifiedAccess>]
module Foo7019 =
    let foo: Foo7019 = Foo7019.Foo Foo7018.foo
