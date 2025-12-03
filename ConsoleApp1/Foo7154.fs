namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7154 = Foo of Foo7153 | Bar

[<RequireQualifiedAccess>]
module Foo7154 =
    let foo: Foo7154 = Foo7154.Foo Foo7153.foo
