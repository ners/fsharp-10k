namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo767 = Foo of Foo766 | Bar

[<RequireQualifiedAccess>]
module Foo767 =
    let foo: Foo767 = Foo767.Foo Foo766.foo
