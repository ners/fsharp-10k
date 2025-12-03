namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8922 = Foo of Foo8921 | Bar

[<RequireQualifiedAccess>]
module Foo8922 =
    let foo: Foo8922 = Foo8922.Foo Foo8921.foo
