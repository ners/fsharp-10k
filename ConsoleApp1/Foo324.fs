namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo324 = Foo of Foo323 | Bar

[<RequireQualifiedAccess>]
module Foo324 =
    let foo: Foo324 = Foo324.Foo Foo323.foo
