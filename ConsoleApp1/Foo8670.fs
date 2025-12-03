namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8670 = Foo of Foo8669 | Bar

[<RequireQualifiedAccess>]
module Foo8670 =
    let foo: Foo8670 = Foo8670.Foo Foo8669.foo
