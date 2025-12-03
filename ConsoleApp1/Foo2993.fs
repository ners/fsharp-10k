namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2993 = Foo of Foo2992 | Bar

[<RequireQualifiedAccess>]
module Foo2993 =
    let foo: Foo2993 = Foo2993.Foo Foo2992.foo
