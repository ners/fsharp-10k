namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8447 = Foo of Foo8446 | Bar

[<RequireQualifiedAccess>]
module Foo8447 =
    let foo: Foo8447 = Foo8447.Foo Foo8446.foo
