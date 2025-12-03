namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8013 = Foo of Foo8012 | Bar

[<RequireQualifiedAccess>]
module Foo8013 =
    let foo: Foo8013 = Foo8013.Foo Foo8012.foo
