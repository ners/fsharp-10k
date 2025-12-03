namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8907 = Foo of Foo8906 | Bar

[<RequireQualifiedAccess>]
module Foo8907 =
    let foo: Foo8907 = Foo8907.Foo Foo8906.foo
