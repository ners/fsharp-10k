namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo794 = Foo of Foo793 | Bar

[<RequireQualifiedAccess>]
module Foo794 =
    let foo: Foo794 = Foo794.Foo Foo793.foo
