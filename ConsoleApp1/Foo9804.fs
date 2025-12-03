namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9804 = Foo of Foo9803 | Bar

[<RequireQualifiedAccess>]
module Foo9804 =
    let foo: Foo9804 = Foo9804.Foo Foo9803.foo
