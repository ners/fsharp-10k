namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo857 = Foo of Foo856 | Bar

[<RequireQualifiedAccess>]
module Foo857 =
    let foo: Foo857 = Foo857.Foo Foo856.foo
