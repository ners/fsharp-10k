namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9752 = Foo of Foo9751 | Bar

[<RequireQualifiedAccess>]
module Foo9752 =
    let foo: Foo9752 = Foo9752.Foo Foo9751.foo
