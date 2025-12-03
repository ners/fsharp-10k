namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4617 = Foo of Foo4616 | Bar

[<RequireQualifiedAccess>]
module Foo4617 =
    let foo: Foo4617 = Foo4617.Foo Foo4616.foo
