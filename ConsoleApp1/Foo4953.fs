namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4953 = Foo of Foo4952 | Bar

[<RequireQualifiedAccess>]
module Foo4953 =
    let foo: Foo4953 = Foo4953.Foo Foo4952.foo
