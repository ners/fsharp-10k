namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8437 = Foo of Foo8436 | Bar

[<RequireQualifiedAccess>]
module Foo8437 =
    let foo: Foo8437 = Foo8437.Foo Foo8436.foo
