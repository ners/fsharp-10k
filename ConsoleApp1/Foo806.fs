namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo806 = Foo of Foo805 | Bar

[<RequireQualifiedAccess>]
module Foo806 =
    let foo: Foo806 = Foo806.Foo Foo805.foo
