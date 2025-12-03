namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8078 = Foo of Foo8077 | Bar

[<RequireQualifiedAccess>]
module Foo8078 =
    let foo: Foo8078 = Foo8078.Foo Foo8077.foo
