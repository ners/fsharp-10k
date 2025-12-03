namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3816 = Foo of Foo3815 | Bar

[<RequireQualifiedAccess>]
module Foo3816 =
    let foo: Foo3816 = Foo3816.Foo Foo3815.foo
