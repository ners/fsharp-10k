namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7429 = Foo of Foo7428 | Bar

[<RequireQualifiedAccess>]
module Foo7429 =
    let foo: Foo7429 = Foo7429.Foo Foo7428.foo
