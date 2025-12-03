namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7469 = Foo of Foo7468 | Bar

[<RequireQualifiedAccess>]
module Foo7469 =
    let foo: Foo7469 = Foo7469.Foo Foo7468.foo
