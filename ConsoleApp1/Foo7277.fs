namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7277 = Foo of Foo7276 | Bar

[<RequireQualifiedAccess>]
module Foo7277 =
    let foo: Foo7277 = Foo7277.Foo Foo7276.foo
