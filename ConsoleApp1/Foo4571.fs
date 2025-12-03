namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4571 = Foo of Foo4570 | Bar

[<RequireQualifiedAccess>]
module Foo4571 =
    let foo: Foo4571 = Foo4571.Foo Foo4570.foo
