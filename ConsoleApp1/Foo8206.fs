namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8206 = Foo of Foo8205 | Bar

[<RequireQualifiedAccess>]
module Foo8206 =
    let foo: Foo8206 = Foo8206.Foo Foo8205.foo
