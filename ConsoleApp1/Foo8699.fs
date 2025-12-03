namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8699 = Foo of Foo8698 | Bar

[<RequireQualifiedAccess>]
module Foo8699 =
    let foo: Foo8699 = Foo8699.Foo Foo8698.foo
