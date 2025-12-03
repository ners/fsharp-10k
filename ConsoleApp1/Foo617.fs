namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo617 = Foo of Foo616 | Bar

[<RequireQualifiedAccess>]
module Foo617 =
    let foo: Foo617 = Foo617.Foo Foo616.foo
