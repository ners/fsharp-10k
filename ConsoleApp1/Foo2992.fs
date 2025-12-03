namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2992 = Foo of Foo2991 | Bar

[<RequireQualifiedAccess>]
module Foo2992 =
    let foo: Foo2992 = Foo2992.Foo Foo2991.foo
