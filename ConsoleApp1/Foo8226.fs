namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8226 = Foo of Foo8225 | Bar

[<RequireQualifiedAccess>]
module Foo8226 =
    let foo: Foo8226 = Foo8226.Foo Foo8225.foo
