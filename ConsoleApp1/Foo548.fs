namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo548 = Foo of Foo547 | Bar

[<RequireQualifiedAccess>]
module Foo548 =
    let foo: Foo548 = Foo548.Foo Foo547.foo
