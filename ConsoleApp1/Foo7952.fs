namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7952 = Foo of Foo7951 | Bar

[<RequireQualifiedAccess>]
module Foo7952 =
    let foo: Foo7952 = Foo7952.Foo Foo7951.foo
