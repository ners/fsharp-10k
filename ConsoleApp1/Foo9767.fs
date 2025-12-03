namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9767 = Foo of Foo9766 | Bar

[<RequireQualifiedAccess>]
module Foo9767 =
    let foo: Foo9767 = Foo9767.Foo Foo9766.foo
