namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8351 = Foo of Foo8350 | Bar

[<RequireQualifiedAccess>]
module Foo8351 =
    let foo: Foo8351 = Foo8351.Foo Foo8350.foo
