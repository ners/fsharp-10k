namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2589 = Foo of Foo2588 | Bar

[<RequireQualifiedAccess>]
module Foo2589 =
    let foo: Foo2589 = Foo2589.Foo Foo2588.foo
