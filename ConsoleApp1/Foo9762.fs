namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9762 = Foo of Foo9761 | Bar

[<RequireQualifiedAccess>]
module Foo9762 =
    let foo: Foo9762 = Foo9762.Foo Foo9761.foo
