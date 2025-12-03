namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7648 = Foo of Foo7647 | Bar

[<RequireQualifiedAccess>]
module Foo7648 =
    let foo: Foo7648 = Foo7648.Foo Foo7647.foo
