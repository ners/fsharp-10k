namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8890 = Foo of Foo8889 | Bar

[<RequireQualifiedAccess>]
module Foo8890 =
    let foo: Foo8890 = Foo8890.Foo Foo8889.foo
