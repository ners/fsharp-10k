namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8891 = Foo of Foo8890 | Bar

[<RequireQualifiedAccess>]
module Foo8891 =
    let foo: Foo8891 = Foo8891.Foo Foo8890.foo
