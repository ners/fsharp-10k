namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7884 = Foo of Foo7883 | Bar

[<RequireQualifiedAccess>]
module Foo7884 =
    let foo: Foo7884 = Foo7884.Foo Foo7883.foo
