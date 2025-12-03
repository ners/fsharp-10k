namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8800 = Foo of Foo8799 | Bar

[<RequireQualifiedAccess>]
module Foo8800 =
    let foo: Foo8800 = Foo8800.Foo Foo8799.foo
