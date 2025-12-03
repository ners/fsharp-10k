namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9835 = Foo of Foo9834 | Bar

[<RequireQualifiedAccess>]
module Foo9835 =
    let foo: Foo9835 = Foo9835.Foo Foo9834.foo
