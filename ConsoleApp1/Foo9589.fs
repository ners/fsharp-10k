namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9589 = Foo of Foo9588 | Bar

[<RequireQualifiedAccess>]
module Foo9589 =
    let foo: Foo9589 = Foo9589.Foo Foo9588.foo
