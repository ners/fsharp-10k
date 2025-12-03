namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo846 = Foo of Foo845 | Bar

[<RequireQualifiedAccess>]
module Foo846 =
    let foo: Foo846 = Foo846.Foo Foo845.foo
