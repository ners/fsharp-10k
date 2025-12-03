namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8352 = Foo of Foo8351 | Bar

[<RequireQualifiedAccess>]
module Foo8352 =
    let foo: Foo8352 = Foo8352.Foo Foo8351.foo
