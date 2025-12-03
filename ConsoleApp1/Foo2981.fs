namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2981 = Foo of Foo2980 | Bar

[<RequireQualifiedAccess>]
module Foo2981 =
    let foo: Foo2981 = Foo2981.Foo Foo2980.foo
