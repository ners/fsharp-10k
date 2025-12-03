namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9805 = Foo of Foo9804 | Bar

[<RequireQualifiedAccess>]
module Foo9805 =
    let foo: Foo9805 = Foo9805.Foo Foo9804.foo
