namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo766 = Foo of Foo765 | Bar

[<RequireQualifiedAccess>]
module Foo766 =
    let foo: Foo766 = Foo766.Foo Foo765.foo
