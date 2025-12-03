namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7907 = Foo of Foo7906 | Bar

[<RequireQualifiedAccess>]
module Foo7907 =
    let foo: Foo7907 = Foo7907.Foo Foo7906.foo
