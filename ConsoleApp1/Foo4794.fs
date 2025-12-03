namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4794 = Foo of Foo4793 | Bar

[<RequireQualifiedAccess>]
module Foo4794 =
    let foo: Foo4794 = Foo4794.Foo Foo4793.foo
