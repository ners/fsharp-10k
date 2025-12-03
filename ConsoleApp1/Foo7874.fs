namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7874 = Foo of Foo7873 | Bar

[<RequireQualifiedAccess>]
module Foo7874 =
    let foo: Foo7874 = Foo7874.Foo Foo7873.foo
