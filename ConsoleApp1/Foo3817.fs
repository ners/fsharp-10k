namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3817 = Foo of Foo3816 | Bar

[<RequireQualifiedAccess>]
module Foo3817 =
    let foo: Foo3817 = Foo3817.Foo Foo3816.foo
