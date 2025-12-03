namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4727 = Foo of Foo4726 | Bar

[<RequireQualifiedAccess>]
module Foo4727 =
    let foo: Foo4727 = Foo4727.Foo Foo4726.foo
