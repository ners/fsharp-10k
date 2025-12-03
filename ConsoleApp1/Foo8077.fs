namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8077 = Foo of Foo8076 | Bar

[<RequireQualifiedAccess>]
module Foo8077 =
    let foo: Foo8077 = Foo8077.Foo Foo8076.foo
