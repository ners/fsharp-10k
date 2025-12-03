namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9684 = Foo of Foo9683 | Bar

[<RequireQualifiedAccess>]
module Foo9684 =
    let foo: Foo9684 = Foo9684.Foo Foo9683.foo
