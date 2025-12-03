namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4729 = Foo of Foo4728 | Bar

[<RequireQualifiedAccess>]
module Foo4729 =
    let foo: Foo4729 = Foo4729.Foo Foo4728.foo
