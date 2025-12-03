namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7885 = Foo of Foo7884 | Bar

[<RequireQualifiedAccess>]
module Foo7885 =
    let foo: Foo7885 = Foo7885.Foo Foo7884.foo
