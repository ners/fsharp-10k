namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9737 = Foo of Foo9736 | Bar

[<RequireQualifiedAccess>]
module Foo9737 =
    let foo: Foo9737 = Foo9737.Foo Foo9736.foo
