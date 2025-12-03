namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo60 = Foo of Foo59 | Bar

[<RequireQualifiedAccess>]
module Foo60 =
    let foo: Foo60 = Foo60.Foo Foo59.foo
