namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7153 = Foo of Foo7152 | Bar

[<RequireQualifiedAccess>]
module Foo7153 =
    let foo: Foo7153 = Foo7153.Foo Foo7152.foo
