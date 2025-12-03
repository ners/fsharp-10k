namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo307 = Foo of Foo306 | Bar

[<RequireQualifiedAccess>]
module Foo307 =
    let foo: Foo307 = Foo307.Foo Foo306.foo
