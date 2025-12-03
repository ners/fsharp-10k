namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7846 = Foo of Foo7845 | Bar

[<RequireQualifiedAccess>]
module Foo7846 =
    let foo: Foo7846 = Foo7846.Foo Foo7845.foo
