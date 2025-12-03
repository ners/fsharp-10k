namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7863 = Foo of Foo7862 | Bar

[<RequireQualifiedAccess>]
module Foo7863 =
    let foo: Foo7863 = Foo7863.Foo Foo7862.foo
