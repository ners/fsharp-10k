namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7935 = Foo of Foo7934 | Bar

[<RequireQualifiedAccess>]
module Foo7935 =
    let foo: Foo7935 = Foo7935.Foo Foo7934.foo
