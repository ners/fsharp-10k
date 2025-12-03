namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7757 = Foo of Foo7756 | Bar

[<RequireQualifiedAccess>]
module Foo7757 =
    let foo: Foo7757 = Foo7757.Foo Foo7756.foo
