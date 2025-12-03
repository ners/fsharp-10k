namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2540 = Foo of Foo2539 | Bar

[<RequireQualifiedAccess>]
module Foo2540 =
    let foo: Foo2540 = Foo2540.Foo Foo2539.foo
