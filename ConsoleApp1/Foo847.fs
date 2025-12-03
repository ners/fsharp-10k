namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo847 = Foo of Foo846 | Bar

[<RequireQualifiedAccess>]
module Foo847 =
    let foo: Foo847 = Foo847.Foo Foo846.foo
