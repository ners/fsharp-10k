namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4664 = Foo of Foo4663 | Bar

[<RequireQualifiedAccess>]
module Foo4664 =
    let foo: Foo4664 = Foo4664.Foo Foo4663.foo
