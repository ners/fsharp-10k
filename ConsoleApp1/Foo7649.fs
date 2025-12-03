namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7649 = Foo of Foo7648 | Bar

[<RequireQualifiedAccess>]
module Foo7649 =
    let foo: Foo7649 = Foo7649.Foo Foo7648.foo
