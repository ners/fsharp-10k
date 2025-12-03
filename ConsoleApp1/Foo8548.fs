namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8548 = Foo of Foo8547 | Bar

[<RequireQualifiedAccess>]
module Foo8548 =
    let foo: Foo8548 = Foo8548.Foo Foo8547.foo
