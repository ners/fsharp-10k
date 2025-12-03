namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8660 = Foo of Foo8659 | Bar

[<RequireQualifiedAccess>]
module Foo8660 =
    let foo: Foo8660 = Foo8660.Foo Foo8659.foo
