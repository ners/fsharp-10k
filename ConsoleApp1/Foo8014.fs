namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8014 = Foo of Foo8013 | Bar

[<RequireQualifiedAccess>]
module Foo8014 =
    let foo: Foo8014 = Foo8014.Foo Foo8013.foo
