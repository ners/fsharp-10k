namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo905 = Foo of Foo904 | Bar

[<RequireQualifiedAccess>]
module Foo905 =
    let foo: Foo905 = Foo905.Foo Foo904.foo
