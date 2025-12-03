namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo106 = Foo of Foo105 | Bar

[<RequireQualifiedAccess>]
module Foo106 =
    let foo: Foo106 = Foo106.Foo Foo105.foo
