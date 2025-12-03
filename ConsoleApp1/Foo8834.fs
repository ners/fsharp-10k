namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8834 = Foo of Foo8833 | Bar

[<RequireQualifiedAccess>]
module Foo8834 =
    let foo: Foo8834 = Foo8834.Foo Foo8833.foo
