namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo603 = Foo of Foo602 | Bar

[<RequireQualifiedAccess>]
module Foo603 =
    let foo: Foo603 = Foo603.Foo Foo602.foo
