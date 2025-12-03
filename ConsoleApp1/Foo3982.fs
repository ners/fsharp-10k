namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3982 = Foo of Foo3981 | Bar

[<RequireQualifiedAccess>]
module Foo3982 =
    let foo: Foo3982 = Foo3982.Foo Foo3981.foo
