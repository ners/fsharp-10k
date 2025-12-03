namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7397 = Foo of Foo7396 | Bar

[<RequireQualifiedAccess>]
module Foo7397 =
    let foo: Foo7397 = Foo7397.Foo Foo7396.foo
