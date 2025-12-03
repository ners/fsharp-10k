namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4839 = Foo of Foo4838 | Bar

[<RequireQualifiedAccess>]
module Foo4839 =
    let foo: Foo4839 = Foo4839.Foo Foo4838.foo
