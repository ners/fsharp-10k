namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7983 = Foo of Foo7982 | Bar

[<RequireQualifiedAccess>]
module Foo7983 =
    let foo: Foo7983 = Foo7983.Foo Foo7982.foo
