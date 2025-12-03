namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo66 = Foo of Foo65 | Bar

[<RequireQualifiedAccess>]
module Foo66 =
    let foo: Foo66 = Foo66.Foo Foo65.foo
