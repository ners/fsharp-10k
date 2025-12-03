namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7037 = Foo of Foo7036 | Bar

[<RequireQualifiedAccess>]
module Foo7037 =
    let foo: Foo7037 = Foo7037.Foo Foo7036.foo
