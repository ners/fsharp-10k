namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8923 = Foo of Foo8922 | Bar

[<RequireQualifiedAccess>]
module Foo8923 =
    let foo: Foo8923 = Foo8923.Foo Foo8922.foo
