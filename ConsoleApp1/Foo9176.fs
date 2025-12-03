namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9176 = Foo of Foo9175 | Bar

[<RequireQualifiedAccess>]
module Foo9176 =
    let foo: Foo9176 = Foo9176.Foo Foo9175.foo
