namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo672 = Foo of Foo671 | Bar

[<RequireQualifiedAccess>]
module Foo672 =
    let foo: Foo672 = Foo672.Foo Foo671.foo
