namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8715 = Foo of Foo8714 | Bar

[<RequireQualifiedAccess>]
module Foo8715 =
    let foo: Foo8715 = Foo8715.Foo Foo8714.foo
