namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7618 = Foo of Foo7617 | Bar

[<RequireQualifiedAccess>]
module Foo7618 =
    let foo: Foo7618 = Foo7618.Foo Foo7617.foo
