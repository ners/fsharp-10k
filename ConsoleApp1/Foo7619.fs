namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7619 = Foo of Foo7618 | Bar

[<RequireQualifiedAccess>]
module Foo7619 =
    let foo: Foo7619 = Foo7619.Foo Foo7618.foo
