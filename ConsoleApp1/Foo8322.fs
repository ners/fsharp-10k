namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8322 = Foo of Foo8321 | Bar

[<RequireQualifiedAccess>]
module Foo8322 =
    let foo: Foo8322 = Foo8322.Foo Foo8321.foo
