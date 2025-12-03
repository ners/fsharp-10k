namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9515 = Foo of Foo9514 | Bar

[<RequireQualifiedAccess>]
module Foo9515 =
    let foo: Foo9515 = Foo9515.Foo Foo9514.foo
