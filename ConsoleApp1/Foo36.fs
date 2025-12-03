namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo36 = Foo of Foo35 | Bar

[<RequireQualifiedAccess>]
module Foo36 =
    let foo: Foo36 = Foo36.Foo Foo35.foo
