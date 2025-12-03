namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo895 = Foo of Foo894 | Bar

[<RequireQualifiedAccess>]
module Foo895 =
    let foo: Foo895 = Foo895.Foo Foo894.foo
