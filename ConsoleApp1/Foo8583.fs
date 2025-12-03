namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8583 = Foo of Foo8582 | Bar

[<RequireQualifiedAccess>]
module Foo8583 =
    let foo: Foo8583 = Foo8583.Foo Foo8582.foo
