namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6728 = Foo of Foo6727 | Bar

[<RequireQualifiedAccess>]
module Foo6728 =
    let foo: Foo6728 = Foo6728.Foo Foo6727.foo
