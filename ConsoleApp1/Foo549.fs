namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo549 = Foo of Foo548 | Bar

[<RequireQualifiedAccess>]
module Foo549 =
    let foo: Foo549 = Foo549.Foo Foo548.foo
