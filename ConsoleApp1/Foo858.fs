namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo858 = Foo of Foo857 | Bar

[<RequireQualifiedAccess>]
module Foo858 =
    let foo: Foo858 = Foo858.Foo Foo857.foo
