namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8735 = Foo of Foo8734 | Bar

[<RequireQualifiedAccess>]
module Foo8735 =
    let foo: Foo8735 = Foo8735.Foo Foo8734.foo
