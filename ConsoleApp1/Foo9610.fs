namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9610 = Foo of Foo9609 | Bar

[<RequireQualifiedAccess>]
module Foo9610 =
    let foo: Foo9610 = Foo9610.Foo Foo9609.foo
