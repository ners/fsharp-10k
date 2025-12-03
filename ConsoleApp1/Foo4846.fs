namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4846 = Foo of Foo4845 | Bar

[<RequireQualifiedAccess>]
module Foo4846 =
    let foo: Foo4846 = Foo4846.Foo Foo4845.foo
