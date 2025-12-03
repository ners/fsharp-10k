namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8202 = Foo of Foo8201 | Bar

[<RequireQualifiedAccess>]
module Foo8202 =
    let foo: Foo8202 = Foo8202.Foo Foo8201.foo
