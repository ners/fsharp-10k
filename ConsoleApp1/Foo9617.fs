namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9617 = Foo of Foo9616 | Bar

[<RequireQualifiedAccess>]
module Foo9617 =
    let foo: Foo9617 = Foo9617.Foo Foo9616.foo
