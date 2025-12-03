namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7886 = Foo of Foo7885 | Bar

[<RequireQualifiedAccess>]
module Foo7886 =
    let foo: Foo7886 = Foo7886.Foo Foo7885.foo
