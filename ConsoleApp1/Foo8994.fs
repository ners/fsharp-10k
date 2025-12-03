namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8994 = Foo of Foo8993 | Bar

[<RequireQualifiedAccess>]
module Foo8994 =
    let foo: Foo8994 = Foo8994.Foo Foo8993.foo
