namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7966 = Foo of Foo7965 | Bar

[<RequireQualifiedAccess>]
module Foo7966 =
    let foo: Foo7966 = Foo7966.Foo Foo7965.foo
