namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4981 = Foo of Foo4980 | Bar

[<RequireQualifiedAccess>]
module Foo4981 =
    let foo: Foo4981 = Foo4981.Foo Foo4980.foo
