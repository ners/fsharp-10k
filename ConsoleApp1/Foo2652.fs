namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2652 = Foo of Foo2651 | Bar

[<RequireQualifiedAccess>]
module Foo2652 =
    let foo: Foo2652 = Foo2652.Foo Foo2651.foo
