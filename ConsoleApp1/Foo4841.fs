namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4841 = Foo of Foo4840 | Bar

[<RequireQualifiedAccess>]
module Foo4841 =
    let foo: Foo4841 = Foo4841.Foo Foo4840.foo
