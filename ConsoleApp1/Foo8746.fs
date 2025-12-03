namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8746 = Foo of Foo8745 | Bar

[<RequireQualifiedAccess>]
module Foo8746 =
    let foo: Foo8746 = Foo8746.Foo Foo8745.foo
